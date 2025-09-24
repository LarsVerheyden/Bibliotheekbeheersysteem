using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Bib_Lars_Verheyden_2025
{
    internal class Magazine : ReadingRoomItem
    {
		// properties

		private byte month;

		public byte Month
		{
			get { return month; }
            set
            {
                if (value > 12)
                {
                    Console.WriteLine("De maand is maximaal 12");
                }
                else
                {
                    month = value;
                }
            }
        }


		private uint year;

		public uint Year
		{
			get { return year; }
            set
            {
                if (value > 2500)
                {
                    Console.WriteLine("Het jaartal is maximaal 2500");
                }
                else
                {
                    year = value;
                }
            }
        }

        public override string Identification
        {
            get
            {
                string magazineShort;

                switch (Title.ToLower())
                {
                    case "data news":
                        magazineShort = "DN";
                        break;
                    case "national geographic":
                        magazineShort = "NG";
                        break;
                    case "humo":
                        magazineShort = "HU";
                        break;
                    case "libelle":
                        magazineShort = "LBL";
                        break;
                    case "knack":
                        magazineShort = "KN";
                        break;
                    case "flair":
                        magazineShort = "FL";
                        break;
                    case "joepie":
                        magazineShort = "JOE";
                        break;
                    default:
                        magazineShort = "NG"; // = Niet gekend
                        break;
                }

                string month2digits = Month.ToString("D2");
                return $"{magazineShort}{month2digits}{Year}";
            }
        }

        public override string Categorie
        {
            get
            {
                return "Maandblad";
            }
        }

        // constructor

        public Magazine(string title, string publisher, byte month, uint year) : base(title, publisher)
        {
            this.Month = month;
            this.Year = year;
        }
    }
}
