using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;

namespace Dipl2
{
    public delegate void NewSoundEventHandler(object sender, NewSoundEventArgs e);

    class Sound
    {
        List<SoundEfekt> activeSounds;
        public static event NewSoundEventHandler NewSound;

        public static void OnNewSound(String name)
        {
            if (NewSound != null)
            {
                NewSound(null, new NewSoundEventArgs(name));
            }
        }

        private struct SoundEfekt
        {
            public SoundEffect soundEffect;
            public SoundEffectInstance soundEffectInstance;
        }

        public Sound()
        {
            NewSound += newSoundEffect;
            activeSounds = new List<SoundEfekt>();
        }

        public void Update()
        {
            List<SoundEfekt> removeList = new List<SoundEfekt>();
            foreach (SoundEfekt soundEfekt in activeSounds)
            {
                if (soundEfekt.soundEffectInstance.State != SoundState.Playing)
                    removeList.Add(soundEfekt);
            }
            foreach (SoundEfekt soundEfekt in removeList)
                activeSounds.Remove(soundEfekt);
        }

        public void newSoundEffect(object sender, NewSoundEventArgs eventArgs)
        {
            SoundEfekt soundEfekt;
            soundEfekt.soundEffect = Globals.loader.sound.GetData(eventArgs.type);
            soundEfekt.soundEffectInstance = soundEfekt.soundEffect.CreateInstance();
            soundEfekt.soundEffectInstance.Volume = Constants.volume / 2.0f;
            activeSounds.Add(soundEfekt);
            soundEfekt.soundEffectInstance.Play();
        }
    }
}
