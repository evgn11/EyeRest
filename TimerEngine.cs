using System;

namespace EyeRest
{
    public sealed class TimerEngine
    {
        private int workDuration;
        private int restDuration;

        public bool Resting { get; private set; }
        public int Remaining { get; private set; }

        public TimerEngine()
        {
            Reset(20 * 60, 20);
        }

        public void Reset(int workSeconds, int restSeconds)
        {
            if (workSeconds <= 0) throw new ArgumentOutOfRangeException("workSeconds");
            if (restSeconds <= 0) throw new ArgumentOutOfRangeException("restSeconds");

            workDuration = workSeconds;
            restDuration = restSeconds;
            Skip();
        }

        public void Advance(int seconds)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException("seconds");
            if (seconds < Remaining)
            {
                Remaining -= seconds;
                return;
            }

            // После задержки таймера даём пользователю полный новый интервал.
            if (Resting) Skip();
            else StartBreak();
        }

        public void StartBreak()
        {
            Resting = true;
            Remaining = restDuration;
        }

        public void Skip()
        {
            Resting = false;
            Remaining = workDuration;
        }
    }
}

namespace EyeRest
{
    // Both countdowns measure work time. Rest time is excluded.
    internal sealed class Schedule
    {
        int shortPeriod, exercisePeriod, shortLeft, exerciseLeft;
        public int Seconds { get { return Math.Min(shortLeft, exerciseLeft); } }
        public bool Guided { get { return exerciseLeft <= shortLeft; } }
        public bool HasExercise { get { return exercisePeriod != int.MaxValue; } }

        public void Reset(int pauses, int exercises)
        {
            if (pauses < 0 || exercises < 0 || (pauses == 0 && exercises == 0))
                throw new ArgumentOutOfRangeException();
            shortLeft = shortPeriod = pauses == 0 ? int.MaxValue : pauses * 60;
            exerciseLeft = exercisePeriod = exercises == 0 ? int.MaxValue : exercises * 60;
        }

        public void Complete(bool manual)
        {
            int delta = Seconds;
            if (shortPeriod != int.MaxValue)
                shortLeft = manual || shortLeft == delta ? shortPeriod : shortLeft - delta;
            if (HasExercise)
                exerciseLeft = manual || exerciseLeft == delta ? exercisePeriod : exerciseLeft - delta;
        }
    }
}
