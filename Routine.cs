using System.Collections.Generic;

namespace EyeRest
{
    static class Routine
    {
        internal sealed class Action
        {
            public readonly int Clip, Seconds;
            public readonly string Title, Text;
            public Action(int clip, int seconds, string title, string text)
            {
                Clip=clip; Seconds=seconds; Title=title; Text=text;
            }
        }

        public const int DistanceSeconds=20;
        public static readonly Action[] Steps;
        public static readonly int Duration;

        static Routine()
        {
            var steps=new List<Action>();
            steps.Add(new Action(0,DistanceSeconds,"ВЗГЛЯД ВДАЛЬ",
                "Посмотрите на предмет примерно в 6 метрах от вас."));
            for(int i=1;i<=5;i++) {
                string title="ФОКУС  •  "+i+" ИЗ 5";
                steps.Add(new Action(i==1?1:3,2,title,
                    "Посмотрите на палец в 25–30 см от лица."));
                steps.Add(new Action(2,2,title,"Переведите взгляд вдаль."));
            }
            for(int i=1;i<=6;i++) {
                string title="ЖМУРКИ  •  "+i+" ИЗ 6";
                steps.Add(new Action(i==1?5:7,4,title,"Зажмурьтесь без усилия."));
                steps.Add(new Action(6,2,title,"Расслабьте веки."));
            }
            steps.Add(new Action(8,3,"МОРГАНИЕ","Быстро поморгайте."));
            steps.Add(new Action(9,10,"ЛЁГКИЙ МАССАЖ",
                "Прикройте веки чистыми ладонями. Легко помассируйте\nобласть вокруг глаз, не надавливая на них."));
            Steps=steps.ToArray();
            foreach(var step in Steps) Duration+=step.Seconds;
        }

        public static int Step(bool guided, int elapsed)
        {
            if(!guided) return 0;
            for(int i=0;i<Steps.Length-1;i++) {
                elapsed-=Steps[i].Seconds;
                if(elapsed<0) return i;
            }
            return Steps.Length-1;
        }

        public static int Remaining(bool guided,int elapsed)
        {
            int step=Step(guided,elapsed);
            int end=0;
            for(int i=0;i<=step;i++) end+=Steps[i].Seconds;
            return end-elapsed;
        }

        public static string Title(bool guided, int elapsed)
        {
            return guided ? "ЗАРЯДКА  •  "+Steps[Step(true,elapsed)].Title : "ПЕРЕРЫВ  •  ВЗГЛЯД ВДАЛЬ";
        }
    }
}
