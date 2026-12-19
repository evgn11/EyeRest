using System;
using System.Media;
using System.Threading.Tasks;

namespace EyeRest
{
    sealed class Voice : IDisposable
    {
        volatile SoundPlayer player;
        Task<bool> playback;
        internal string LastClip { get; private set; }
        public bool Available { get; private set; }

        public Voice() { Available=true; }

        public bool Playing
        {
            get {
                if(playback==null) return false;
                if(!playback.IsCompleted) return true;
                Available=playback.Result;
                return false;
            }
        }

        public void Say(int variant, int step)
        {
            Stop();
            LastClip=(variant==0 ? "kseniya" : "xenia")+step+".wav";
            var stream=typeof(Voice).Assembly.GetManifestResourceStream(LastClip);
            Available=stream!=null;
            if(!Available) return;
            var clip=new SoundPlayer(stream);
            player=clip;
            // Wait for actual playback on a worker, keeping the window responsive.
            playback=Task.Run(() => {
                try {
                    clip.Load();
                    if(player!=clip) return false;
                    clip.PlaySync();
                    return true;
                } catch(Exception) { return false; }
                finally { stream.Dispose(); }
            });
        }

        public void Stop()
        {
            var clip=player;
            player=null;
            if(clip==null) return;
            if(!playback.IsCompleted) clip.Stop();
            playback.ContinueWith(t=>clip.Dispose());
            playback=null;
        }

        public void Dispose() { Stop(); }
    }
}
