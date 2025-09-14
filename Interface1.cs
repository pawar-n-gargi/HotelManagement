using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal interface Interface1
    {



        interface IPlayable
        {
            void Play();
        }




        class VideoPlayer : IPlayable
        {
            public void Play()
            {
                Console.WriteLine("Playing video...");
            }
        }


        class MusicPlayer : IPlayable
        {
            public void Play()
            {
                Console.WriteLine("Playing music...");
            }
        }


        class Program
        {
            static void Main(string[] args)
            {
                IPlayable video = new VideoPlayer();
                IPlayable music = new MusicPlayer();

                video.Play();
                music.Play();

                Console.ReadLine();
            }
        }

    }
}
