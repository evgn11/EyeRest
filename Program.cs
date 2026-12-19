using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace EyeRest
{
    sealed class MainWindow : Form
    {
        readonly TimerEngine engine = new TimerEngine();
        readonly Timer timer = new Timer { Interval = 250 };
        readonly Stopwatch clock = new Stopwatch();
        readonly NotifyIcon tray = new NotifyIcon();
        readonly string file = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "EyeRest", "settings.txt");
        readonly Color ink = Color.FromArgb(21, 64, 67);
        readonly Color teal = Color.FromArgb(8, 110, 99);
        Label status, time, tip;
        NumericUpDown minutes;
        Button pause, start, save, shortBreak;
        bool paused, returnHidden, exit;
        long elapsed;
        readonly Voice voice = new Voice();
        CheckBox narration;
        ComboBox profiles;
        NumericUpDown exerciseMinutes;
        readonly Schedule schedule=new Schedule();
        readonly int[][] presets={ new[]{0,45,20}, new[]{20,0,20}, new[]{20,45,20}, new[]{0,45,20} };
        int selectedProfile, appliedProfile;
        int[] savedCustom;
        bool manual;
        internal string LastClip { get { return voice.LastClip; } }
        Label voiceStatus;
        ComboBox variants;
        Button preview;
        Control[] homeControls, settingsControls;
        bool settingsOpen, restoreSettings;

        void ShowSettings(bool open)
        {
            settingsOpen=open;
            foreach(Control c in homeControls) c.Visible=!open;
            foreach(Control c in settingsControls) c.Visible=open;
            if(!open) voice.Stop();
        }
        int activeVoice;
        bool guided, spoken;
        bool prompting;
        int total, lastStep = -1;

        void ShowVoiceStatus()
        {
            voiceStatus.Text = narration.Checked && !voice.Available
                ? "Не удалось включить звук. Подсказки будут на экране."
                : "Выбранный голос сохраняется сразу.";
        }

        [STAThread]
        static void Main()
        {
            bool first;
            using (var mutex = new System.Threading.Mutex(false, "Local\\EyeRestTimer_4100", out first))
            {
                if (!first) { MessageBox.Show("EyeRest уже работает. Нажмите значок рядом с часами."); return; }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainWindow());
            }
        }

        T Add<T>(T c, int x, int y, int w, int h, string text, float size, bool bold = false) where T : Control
        {
            c.SetBounds(x,y,w,h);
            c.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
            c.ForeColor = ink;
            c.Text = text;
            Controls.Add(c);
            return c;
        }

        Label Line(int y, int h, string text, float size, bool bold = false)
        {
            return Add(new Label { TextAlign = ContentAlignment.MiddleCenter }, 12,y,536,h,text,size,bold);
        }

        Button ActionButton(int x,int y,int w,string title,bool primary, Action action)
        {
            var b = Add(new Button { FlatStyle = FlatStyle.Flat },x,y,w,44,title,15,true);
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = primary ? teal : Color.FromArgb(221,241,236);
            b.ForeColor = primary ? Color.White : ink;
            b.Click += delegate { action(); };
            return b;
        }

        public MainWindow(string settingsPath=null)
        {
            if(settingsPath!=null) file=settingsPath;
            Text = "EyeRest  •  Отдых для глаз";
            Icon = new Icon(typeof(MainWindow), "EyeRest.ico");
            ClientSize = new Size(560,474);
            BackColor = Color.FromArgb(250,253,250);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            var banner = new Panel { Bounds = new Rectangle(0,0,560,145) };
            banner.Paint += (s,e) => Illustration.Draw(e.Graphics, banner.ClientRectangle);
            Controls.Add(banner);
            status = Line(155,26,"",15,true);
            status.ForeColor = teal;
            time = Line(181,71,"",54,true);
            tip = Line(255,62,"",17);
            start = ActionButton(44,328,157,"",true,delegate { ToggleBreak(true); });
            shortBreak = ActionButton(211,328,146,"Перерыв",false,delegate { ToggleBreak(false); });
            pause = ActionButton(367,328,149,"",false,TogglePause);
            ActionButton(171,395,218,"Настройки",false,delegate { ShowSettings(true); });
            Line(445,24,"Крестик сворачивает окно в трей. Выход — через меню значка.",14);
            homeControls=new Control[Controls.Count];
            Controls.CopyTo(homeControls,0);
            profiles=Add(new ComboBox { Name="profiles", DropDownStyle=ComboBoxStyle.DropDownList },44,81,472,30,"",16);
            profiles.Items.AddRange(new object[]{"Зарядка каждые 45 минут","Рекомендация офтальмологов • 20–20–20","Пауза через 20 мин + зарядка через 45 мин","Своя настройка"});
            Add(new Label(),44,119,150,23,"Пауза, мин",15);
            Add(new Label(),200,119,150,23,"Зарядка, мин",15);
            Add(new Label(),355,119,165,23,"Взгляд вдаль, сек",15);
            minutes=Add(new NumericUpDown { Maximum=180 },44,143,135,30,"0",17);
            exerciseMinutes=Add(new NumericUpDown { Maximum=180 },200,143,135,30,"45",17);
            Add(new Label(),355,143,161,30,"20",17);
            Line(174,23,"В своей настройке 0 минут отключает выбранный тип перерыва.",14);
            save=ActionButton(355,249,161,"Применить",false,Save);
            narration=Add(new CheckBox { Checked=true },44,256,280,28,"Голосовые подсказки",15);
            variants=Add(new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList },44,210,225,30,"",16);
            variants.Items.AddRange(new object[]{"Голос 1 • спокойнее","Голос 2 • быстрее"});
            variants.SelectedIndex=0;
            preview=ActionButton(287,201,229,"Прослушать",false,delegate {
                voice.Say(variants.SelectedIndex,0);
                ShowVoiceStatus();
            });
            voiceStatus = Line(297,28,"",14);
            narration.CheckedChanged += delegate { ShowVoiceStatus(); };
            Line(348,28,"«Применить» сохраняет расписание и перезапускает таймер.",14);
            var settingsList=new System.Collections.Generic.List<Control>();
            foreach(Control c in Controls) {
                if(Array.IndexOf(homeControls,c)>=0) continue;
                settingsList.Add(c);
            }
            settingsList.Add(ActionButton(44,18,135,"‹ Назад",false,delegate { ShowSettings(false); }));
            settingsList.Add(Add(new Label { TextAlign=ContentAlignment.MiddleLeft },206,18,310,44,"Настройки",23,true));
            settingsControls=settingsList.ToArray();
            ShowSettings(false);
            LoadSettings();
            savedCustom=(int[])presets[3].Clone();
            profiles.SelectedIndexChanged += delegate {
                if(selectedProfile==3) presets[3]=ReadFields();
                selectedProfile=profiles.SelectedIndex;
                int[] v=presets[selectedProfile];
                minutes.Value=v[0]; exerciseMinutes.Value=v[1];
                Render();
            };
            profiles.SelectedIndex=appliedProfile;
            variants.SelectedIndexChanged += delegate {
                voice.Stop();
                activeVoice=variants.SelectedIndex;
                Persist(appliedProfile,savedCustom,spoken);
            };
            ShowVoiceStatus();
            tray.Icon = Icon;
            tray.BalloonTipClicked += delegate { Reveal(); };
            var menu = new ContextMenuStrip();
            menu.Items.Add("Открыть EyeRest",null,delegate { Reveal(); });
            menu.Items.Add("Выход",null,delegate { exit=true; Close(); });
            tray.ContextMenuStrip = menu;
            tray.MouseClick += (s,e) => { if(e.Button==MouseButtons.Left) Reveal(); };
            tray.Visible = true;
            FormClosing += (s,e) => {
                if (!exit && e.CloseReason==CloseReason.UserClosing) {
                    e.Cancel=true;
                    if(engine.Resting) ToggleBreak();
                    Hide();
                }
            };
            Disposed += delegate { timer.Dispose(); voice.Stop(); voice.Dispose(); tray.Dispose(); menu.Dispose(); };
            Resize += delegate { if(WindowState==FormWindowState.Minimized) Hide(); };
            timer.Tick += delegate {
                if(prompting) {
                    if(!voice.Playing) PromptFinished();
                    return;
                }
                long now=clock.ElapsedMilliseconds/1000;
                if(paused || now==elapsed) return;
                int delta=(int)Math.Min(int.MaxValue,now-elapsed);
                elapsed=now;
                Advance(delta);
            };
            ResetTimer();
            timer.Start();
        }

        internal void PromptFinished()
        {
            if(!prompting) return;
            prompting=false;
            elapsed=0;
            clock.Restart();
            Render();
        }

        internal void Advance(int delta)
        {
            if(paused || prompting) return;
            bool before=engine.Resting;
            // A delayed UI tick must not skip the next instruction.
            if(before) delta=Math.Min(delta,Routine.Remaining(guided,total-engine.Remaining));
            engine.Advance(delta);
            if(before!=engine.Resting) { if(before) NextWork(); ChangeMode(true); }
            else Render();
        }

        void Reveal() { Show(); WindowState=FormWindowState.Normal; Activate(); }

        int[] ReadFields()
        {
            return new[]{(int)minutes.Value,(int)exerciseMinutes.Value,Routine.DistanceSeconds};
        }

        void LoadSettings()
        {
            try {
                if(!File.Exists(file)) return;
                string[] v=File.ReadAllLines(file);
                int a,b,c,profile;
                if(v.Length==7 && v[0]=="v2" && int.TryParse(v[1],out profile)
                    && profile>=0 && profile<=3 && int.TryParse(v[2],out a) && a>=0 && a<=180
                    && int.TryParse(v[3],out b) && b>=0 && b<=180 && a+b>0
                    && int.TryParse(v[4],out c) && c>=10 && c<=300) {
                    appliedProfile=profile; presets[3]=new[]{a,b,c};
                    narration.Checked=v[5]=="1"; variants.SelectedIndex=v[6]=="1"?1:0;
                } else if(v.Length>=2 && int.TryParse(v[0],out a) && a>0 && a<=120
                    && int.TryParse(v[1],out b) && b>=10 && b<=300) {
                    bool legacyExercise=v.Length<3 || v[2]=="1";
                    presets[3]=new[]{legacyExercise?0:a,legacyExercise?a:0,b};
                    appliedProfile=legacyExercise && a==20 && b==20 ? 0 : 3;
                    if(v.Length>=4) narration.Checked=v[3]=="1";
                    if(v.Length>=5) variants.SelectedIndex=v[4]=="1"?1:0;
                }
            } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }

        bool Persist(int profile,int[] custom,bool speech)
        {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllLines(file,new[]{"v2",profile.ToString(),custom[0].ToString(),
                    custom[1].ToString(),custom[2].ToString(),speech?"1":"0",activeVoice.ToString()});
                return true;
            } catch(Exception e) {
                MessageBox.Show("Настройки не сохранены. "+e.Message);
                return false;
            }
        }

        void Save()
        {
            if(selectedProfile==3) presets[3]=ReadFields();
            if(presets[3][0]+presets[3][1]==0) {
                if(selectedProfile==3) { MessageBox.Show("Укажите интервал паузы или зарядки."); return; }
                presets[3]=(int[])savedCustom.Clone();
            }
            if(!Persist(selectedProfile,presets[3],narration.Checked)) return;
            savedCustom=(int[])presets[3].Clone();
            appliedProfile=selectedProfile;
            ResetTimer();
            ShowSettings(false);
        }

        void ResetTimer()
        {
            spoken=narration.Checked; activeVoice=variants.SelectedIndex; voice.Stop();
            int[] v=presets[appliedProfile];
            schedule.Reset(v[0],v[1]);
            PlanWork();
            paused=false; elapsed=0; clock.Restart(); Render();
        }

        void PlanWork()
        {
            guided=schedule.Guided;
            total=guided ? Routine.Duration : Routine.DistanceSeconds;
            engine.Reset(schedule.Seconds,total);
        }

        void NextWork()
        {
            schedule.Complete(manual);
            manual=false;
            PlanWork();
        }

        void TogglePause()
        {
            paused=!paused;
            if(paused) {
                clock.Stop(); voice.Stop();
                if(prompting) { prompting=false; lastStep=-1; }
            }
            else clock.Start();
            Render();
        }

        void ToggleBreak(bool withExercise=false)
        {
            if(engine.Resting) NextWork();
            else {
                manual=true;
                guided=withExercise;
                total=guided ? Routine.Duration : Routine.DistanceSeconds;
                engine.Reset(schedule.Seconds,total);
                engine.StartBreak();
            }
            ChangeMode();
        }

        void ChangeMode(bool automatic=false)
        {
            paused=false; elapsed=0; clock.Restart();
            lastStep=-1; prompting=false;
            voice.Stop();
            TopMost=engine.Resting;
            if(engine.Resting) {
                restoreSettings=settingsOpen;
                if(settingsOpen) ShowSettings(false);
                returnHidden=!Visible;
                Reveal();
            } else {
                if(returnHidden) Hide();
                if(restoreSettings) ShowSettings(true);
                restoreSettings=false;
            }
            System.Media.SystemSounds.Asterisk.Play();
            Render();
            if(automatic) {
                string title=engine.Resting ? (guided ? "Время зарядки для глаз" : "Время перерыва") : "Перерыв окончен";
                string body=engine.Resting ? tip.Text : "Можно вернуться к работе.";
                tray.ShowBalloonTip(5000,"EyeRest • "+title,body,ToolTipIcon.Info);
                if(!engine.Resting && spoken) voice.Say(activeVoice,4);
            }
        }

        void Render()
        {
            bool rest=engine.Resting;
            status.Text=paused ? "ТАЙМЕР НА ПАУЗЕ" : rest ? Routine.Title(guided,total-engine.Remaining) : guided ? "ДО ЗАРЯДКИ" : "ДО ПАУЗЫ";
            if(rest) {
                int step=Routine.Step(guided,total-engine.Remaining);
                tip.Text=Routine.Steps[step].Text;
                if(!paused && step!=lastStep) {
                    lastStep=step;
                    elapsed=0;
                    clock.Restart();
                    if(spoken) {
                        clock.Stop();
                        prompting=true;
                        voice.Say(activeVoice,Routine.Steps[step].Clip);
                        ShowVoiceStatus();
                    }
                }
            } else {
                tip.Text=guided ? "Взгляд вдаль, смена фокуса, жмурки и моргание.\nВ конце — лёгкий массаж вокруг глаз."
                    : "Выберите дальний предмет, например дерево за окном.\nВо время перерыва переведите на него взгляд.";
            }
            int left=rest ? Routine.Remaining(guided,total-engine.Remaining) : engine.Remaining;
            time.Text=String.Format("{0:00}:{1:00}",left/60,left%60);
            if(prompting) status.Text+="  •  ИНСТРУКЦИЯ";
            tray.Text="EyeRest • "+status.Text+" "+time.Text;
            variants.Enabled=preview.Enabled=profiles.Enabled=narration.Enabled=!rest;
            start.Text=rest ? "Завершить перерыв" : "Зарядка";
            start.Width=rest ? 313 : 157;
            shortBreak.Visible=!settingsOpen && !rest;
            pause.Text=paused ? "Продолжить" : "Пауза";
            minutes.Enabled=exerciseMinutes.Enabled=!rest && selectedProfile==3;
            save.Enabled=!rest;
        }
    }
}
