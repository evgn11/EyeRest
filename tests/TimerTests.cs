using System;

namespace EyeRest
{
    static class TimerTests
    {
        static void Check(TimerEngine timer, bool resting, int remaining)
        {
            if (timer.Resting != resting || timer.Remaining != remaining)
                throw new Exception(string.Format("Expected ({0}, {1}), got ({2}, {3})",
                    resting, remaining, timer.Resting, timer.Remaining));
        }

        static void ExpectInvalid(Action action)
        {
            try { action(); }
            catch (ArgumentOutOfRangeException) { return; }
            throw new Exception("Expected ArgumentOutOfRangeException");
        }

        static void Main()
        {
            var timer = new TimerEngine();
            Check(timer, false, 1200);
            timer.Reset(60, 10);
            timer.Advance(0);
            Check(timer, false, 60);
            timer.Advance(59);
            Check(timer, false, 1);
            timer.Advance(1);
            Check(timer, true, 10);
            timer.Advance(3);
            Check(timer, true, 7);
            timer.Advance(7);
            Check(timer, false, 60);
            timer.Advance(int.MaxValue);
            Check(timer, true, 10);
            timer.Advance(int.MaxValue);
            Check(timer, false, 60);
            timer.StartBreak();
            Check(timer, true, 10);
            timer.Skip();
            Check(timer, false, 60);
            timer.StartBreak();
            timer.Reset(1, 2);
            Check(timer, false, 1);
            ExpectInvalid(() => timer.Reset(0, 10));
            ExpectInvalid(() => timer.Reset(30, -1));
            ExpectInvalid(() => timer.Advance(-1));
            Check(timer, false, 1);
            timer.Advance(1);
            Check(timer, true, 2);
            timer.Advance(2);
            Check(timer, false, 1);
            var schedule=new Schedule();
            schedule.Reset(20,45);
            int work=0;
            foreach(int due in new[]{20,40,45,60,80,90,100,120,135,140,160,180,200}) {
                work+=schedule.Seconds/60;
                if(work!=due || schedule.Guided!=(due%45==0)) throw new Exception("schedule");
                schedule.Complete(false);
            }
            ExpectInvalid(()=>schedule.Reset(0,0));
            Console.WriteLine("Timer tests passed.");
        }
    }
}
