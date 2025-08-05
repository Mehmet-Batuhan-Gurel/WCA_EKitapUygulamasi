using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WCA_EKitapUygulamasi
{
    class BaseKitap
    {
        private string _ad;
        public string Ad {

            get => _ad;
            
            set
            {
                if (value.Length>150)
                {
                    throw new Exception("BaseKitap Adı 150 karakteri geçemez");
                }
                _ad = value;
            }
        }
        public string YazarAdi { get; set; }
        public string ISBN { get; set; }
        public string Tur { get; set; }

    }
}
