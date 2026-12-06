using System;

namespace YMH219_ImageClassifier.Models
{
    public class ModelHatasi : Exception
    {
        public ModelHatasi(string mesaj) : base(mesaj)
        {
        }

        public ModelHatasi(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
