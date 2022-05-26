using System.Collections.Generic;

namespace EBSU_PRINT_API.Models.Dto
{

    public enum TruckPosition
    {
        front,
        back,
        none
    }


    public class StoreDTO
    {
        public string references { get; set; }
        public string nom { get; set; }
        public List<PackagingDTO> packagings { get; set; }
        public Dictionary<string, List<string>> dimensions { get; set; }
        public ShipToDTO shipTo { get; set; }

        public Dictionary<string, Pair<int>> contenu { get; set; }
        public string appointment { get; set; }
        public System.DateTime? appointmentDate { get; set; }

        public Transporteur transporter { get; set; }
        public Transporteur displayTransporter { get; set; }

        public TruckPosition truckPosition { get; set; }
        public bool collect { get; set; }

        public StoreDTO()
        {
            //packagings = new List<PackagingDTO>();
            //truckPosition = TruckPosition.none;
        }

        //Retourne un dictionnaire pour chaque type de paquet, leur poids et leur quantité
        public Dictionary<string, Pair<int>> GetPackagesInfo()
        {
            Dictionary<string, Pair<int>> result = new Dictionary<string, Pair<int>>
            {
                { "paquet", new Pair<int>(0, 0) },
                { "palette", new Pair<int>(0, 0) },
                { "chep", new Pair<int>(0, 0) }
            };

            foreach (PackagingDTO packaging in packagings)
            {
                foreach (ParcelDTO parcel in packaging.parcels)
                {
                    result[parcel.type].item1++;
                    result[parcel.type].item2 += (int)parcel.weight;
                }
            }
            return result;
        }

        public Dictionary<string, List<string>> GetDimensions()
        {
            Dictionary<string, List<string>> dimensions = new Dictionary<string, List<string>>();
            List<string> palette = new List<string>();
            List<string> chep = new List<string>();
            List<string> paquet = new List<string>();


            foreach (var pack in packagings)
            {

                foreach (var parcel in pack.parcels)
                {

                    string str = "";
                    switch (parcel.type.ToLower())
                    {
                        case "palette":

                            str = parcel.length + "x" + parcel.width + (parcel.height.ToString() == "0" ? "" : ("x" + parcel.height.ToString()));
                            if (!palette.Contains(str))
                            {
                                palette.Add(str);
                            }

                            break;
                        case "chep":

                            str = parcel.length + "x" + parcel.width + (parcel.height.ToString() == "0" ? "" : ("x" + parcel.height.ToString()));
                            if (!chep.Contains(str))
                            {
                                chep.Add(str);
                            }
                            break;
                        case "paquet":

                            str = parcel.length + "x" + parcel.width + (parcel.height.ToString() == "0" ? "" : ("x" + parcel.height.ToString()));
                            if (!paquet.Contains(str))
                            {
                                paquet.Add(str);
                            }
                            break;
                    }

                }

            }


            dimensions.Add("palette", palette);
            dimensions.Add("chep", chep);
            dimensions.Add("paquet", paquet);
            return dimensions;
        }

        public int GetMorceaux()
        {
            int mcx = 0;

            foreach (PackagingDTO packaging in packagings)
            {
                foreach (ParcelDTO parcel in packaging.parcels)
                {
                    mcx += (int)parcel.morceauxNumber;
                }
            }

            return mcx;
        }
    }
}