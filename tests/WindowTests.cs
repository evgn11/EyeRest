using System;
using System.Windows.Forms;
using System.Linq;
using System.IO;

namespace EyeRest
{
    class WindowTests
    {
        static void Settings(MainWindow form)
        {
            var buttons=form.Controls.OfType<Button>();
            var open=buttons.Single(x=>x.Text=="Настройки");
            if(open.Visible) open.PerformClick();
            if(!buttons.Single(x=>x.Text=="Применить").Visible) throw new Exception("settings");
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString(),"settings.txt");
            using (var form = new MainWindow(file)) {
                form.Show();
                Application.DoEvents();
                if(form.Controls.OfType<Label>().Any(x=>x.Text.Contains(@"\n")))
                    throw new Exception("literal newline");
                foreach(string speaker in new[]{"kseniya","xenia"})
                    for(int i=0;i<10;i++)
                        using(var wav=typeof(Voice).Assembly.GetManifestResourceStream(speaker+i+".wav"))
                            if(wav==null || wav.Length<12000 || wav.Length>600044)
                                throw new Exception("voice resource");
                var buttons = form.Controls.OfType<Button>();
                if(form.Controls.OfType<ComboBox>().Any(x=>x.Visible)) throw new Exception("home");
                Settings(form);
                var voices=form.Controls.OfType<ComboBox>().Single(x=>x.Name!="profiles");
                for(int i=0;i<2;i++) {
                    voices.SelectedIndex=i;
                    buttons.Single(x=>x.Text=="Прослушать").PerformClick();
                    if(form.Controls.OfType<Label>().Any(x=>x.Text.Contains("Не удалось включить звук")))
                        throw new Exception("voice preview");
                }
                form.Advance(60);
                voices.SelectedIndex=0;
                buttons.Single(x=>x.Text=="‹ Назад").PerformClick();
                if(!form.Controls.OfType<Label>().Any(x=>x.Text=="44:00")) throw new Exception("voice reset");
                var pause = buttons.Single(x=>x.Text=="Пауза");
                pause.PerformClick();
                if(pause.Text!="Продолжить") throw new Exception("pause");
                pause.PerformClick();
                var start = buttons.Single(x=>x.Text=="Зарядка");
                form.Hide();
                start = buttons.Single(x=>x.Text=="Зарядка");
                form.Show();
                start.PerformClick();
                if(form.LastClip!="kseniya0.wav" || !form.TopMost || start.Text!="Завершить перерыв") throw new Exception("break");
                start.PerformClick();
                if(form.TopMost) throw new Exception("work");
                form.Close();
                if(form.Visible || form.IsDisposed) throw new Exception("tray");
                form.Advance(2700);
                if(!form.Visible || !form.TopMost) throw new Exception("automatic break");
                int[] clips={0,1,2,3,2,3,2,3,2,3,2,5,6,7,6,7,6,7,6,7,6,7,6,8,9};
                int[] durations={20,2,2,2,2,2,2,2,2,2,2,4,2,4,2,4,2,4,2,4,2,4,2,3,10};
                if(Routine.Duration!=89 || Routine.Steps.Length!=25) throw new Exception("sequence");
                for(int i=0;i<clips.Length;i++) {
                    if(form.LastClip!="kseniya"+clips[i]+".wav") throw new Exception("wrong voice");
                    if(!form.Controls.OfType<Label>().Any(x=>x.Text==Routine.Steps[i].Text))
                        throw new Exception("instruction "+i);
                    int duration=durations[i];
                    form.Advance(10);
                    if(form.LastClip!="kseniya"+clips[i]+".wav") throw new Exception("speech used exercise time");
                    form.PromptFinished();
                    form.Advance(duration-1);
                    if(form.LastClip!="kseniya"+clips[i]+".wav" ||
                        !form.Controls.OfType<Label>().Any(x=>x.Text=="00:01"))
                        throw new Exception("short exercise");
                    form.Advance(1);
                }
                if(form.Visible || form.TopMost) throw new Exception("return to tray");
                if(Routine.Step(false,0)!=0 || Routine.Step(true,14)!=0)
                    throw new Exception("routine");
                form.Show();
                Settings(form);
                var profiles=form.Controls.OfType<ComboBox>().Single(x=>x.Name=="profiles");
                profiles.SelectedIndex=1;
                buttons.Single(x=>x.Text=="Применить").PerformClick();
                form.Advance(1200);
                if(form.LastClip!="kseniya0.wav") throw new Exception("20-20-20");
                form.PromptFinished();
                form.Advance(20);
                Settings(form);
                voices.SelectedIndex=1;
                buttons.Single(x=>x.Text=="‹ Назад").PerformClick();
                buttons.Single(x=>x.Text=="Перерыв").PerformClick();
                if(form.LastClip!="xenia0.wav") throw new Exception("fast");
                start.PerformClick();
            }
            using(var form=new MainWindow(file)) {
                form.Show();
                form.Advance(1200);
                if(form.LastClip!="xenia0.wav") throw new Exception("saved fast voice");
                form.PromptFinished();
                form.Advance(20);
                Settings(form);
                form.Controls.OfType<ComboBox>().Single(x=>x.Name!="profiles").SelectedIndex=0;
            }
            using(var form=new MainWindow(file)) {
                form.Show();
                form.Advance(1200);
                if(form.LastClip!="kseniya0.wav") throw new Exception("saved slow voice");
                form.PromptFinished();
                form.Advance(20);
                Settings(form);
                var profiles=form.Controls.OfType<ComboBox>().Single(x=>x.Name=="profiles");
                profiles.SelectedIndex=3;
                var fields=form.Controls.OfType<NumericUpDown>().OrderBy(x=>x.Left).ToArray();
                fields[0].Value=7; fields[1].Value=13;
                var apply=form.Controls.OfType<Button>().Single(x=>x.Text=="Применить");
                apply.PerformClick();
                Settings(form);
                profiles.SelectedIndex=2;
                apply.PerformClick();
            }
            using(var form=new MainWindow(file)) {
                form.Show();
                Settings(form);
                var profiles=form.Controls.OfType<ComboBox>().Single(x=>x.Name=="profiles");
                if(profiles.SelectedIndex!=2) throw new Exception("combined profile");
                profiles.SelectedIndex=3;
                form.Controls.OfType<Button>().Single(x=>x.Text=="Применить").PerformClick();
                Settings(form);
                form.Advance(420);
                if(profiles.Visible) throw new Exception("break over settings");
                if(form.LastClip!="kseniya0.wav") throw new Exception("custom pause");
                form.PromptFinished();
                form.Advance(20);
                if(!profiles.Visible) throw new Exception("restore settings");
                form.Advance(360);
                if(form.LastClip!="kseniya0.wav") throw new Exception("custom exercise");
                var buttons=form.Controls.OfType<Button>();
                buttons.Single(x=>x.Text=="Завершить перерыв").PerformClick();
                Settings(form);
                form.Controls.OfType<ComboBox>().Single(x=>x.Name!="profiles").SelectedIndex=1;
                buttons.Single(x=>x.Text=="‹ Назад").PerformClick();
                var start=buttons.Single(x=>x.Text=="Зарядка");
                start.PerformClick();
                form.PromptFinished();
                form.Advance(20);
                if(form.LastClip!="xenia1.wav") throw new Exception("fast voice step");
                form.Advance(7);
                form.PromptFinished();
                form.Advance(1);
                var pause=buttons.Single(x=>x.Text=="Пауза");
                pause.PerformClick();
                form.Advance(30);
                pause.PerformClick();
                form.Advance(0);
                if(form.LastClip!="xenia1.wav") throw new Exception("pause timing");
                form.Advance(1);
                if(form.LastClip!="xenia2.wav") throw new Exception("resume timing");
                start.PerformClick();
                Settings(form);
                form.Controls.OfType<CheckBox>().Single().Checked=false;
                buttons.Single(x=>x.Text=="Применить").PerformClick();
                start.PerformClick();
                for(int second=0;second<88;second++) form.Advance(1);
                if(!form.TopMost) throw new Exception("early finish");
                form.Advance(1);
                if(form.TopMost || form.LastClip!="xenia2.wav") throw new Exception("silent timing");
                Console.WriteLine("Window tests passed.");
            }
        }
    }
}
