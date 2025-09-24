using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bib_Lars_Verheyden_2025
{
    internal abstract class ReadingRoomItem
    {

		// Properties


		private string title;

		public string Title
		{
			get { return title; }
			
		}

		private string publisher;

		public string Publisher
		{
			get { return publisher; }
			set { publisher = value; }
		}

		public abstract string Identification
		{
			get;
			
		}

		public abstract string Categorie
		{
			get;
			
		}


		// Constructor

		public ReadingRoomItem(string title, string publisher)
		{
			this.title = title;
			this.publisher = publisher;
		}



	}
}
