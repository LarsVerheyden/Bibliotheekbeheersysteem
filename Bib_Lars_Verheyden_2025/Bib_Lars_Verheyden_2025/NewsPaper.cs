using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bib_Lars_Verheyden_2025
{
    internal class NewsPaper : ReadingRoomItem
    {
		//Properties

		private DateTime date;

		public DateTime Date
		{
			get { return date; }
			set { date = value; }
		}

        public override string Identification
        {
            get
            {
                string newsShort;

                switch (Title.ToLower())
                {
                    case "gazet van antwerpen":
                        newsShort = "GVA";
                        break;
                    case "het laatste nieuws":
                        newsShort = "HLN";
                        break;
                    case "de standaard":
                        newsShort = "DS";
                        break;
                    case "de tijd":
                        newsShort = "DT";
                        break;
                    case "de morgen":
                        newsShort = "DM";
                        break;
                    case "het nieuwsblad":
                        newsShort = "HNB";
                        break;
                    case "de zondag":
                        newsShort = "DZ";
                        break;
                    default:
                        newsShort = "NG"; // = Niet gekend
                        break;
                }

                return $"{newsShort}{Date:ddMMyyyy}";
            }
        }

        public override string Categorie
        {
            get
            {
                return "Krant";
            }
        }

        // Constructor

        public NewsPaper(string title, string publisher, DateTime date) : base(title, publisher)
        {
            this.Date = date;
        }




    }
}
