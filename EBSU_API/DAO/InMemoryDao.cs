using EBSUStandardLibrary.MDL.SapModel.DocLineModel;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Models.SapModels;
using System.Diagnostics;
using System.Timers;
using EBSU_API.Models;
using EBSUStandardLibrary.Models.SapModelsStruct;
using EBSUStandardLibrary.Services.SapDocServices.Interface;
using EBSUStandardLibrary.Services.SapDocServices.SapDocLinesServices;
using Timer = System.Timers.Timer;

namespace EBSU_API.DAO
{
    public class InMemoryDao: IInmemoryDao
    {
        public AppSettings _appSettings;
        public List<Oitm> OitmList;
        public List<DocLineStruct> OpenPor1StructWithConvertedQtyList;
        public List<DocLineStruct> OpenPrq1StructWithConvertedQtyList;
        public List<string> ValidItemCodeList;
        public List<DocLineStruct> Rdr1StructList;
        public Dictionary<string, List<Itt1TreeChild>> Itt1Trees;
        public DateTime OldestDocSearch;
        private IServiceScopeFactory Services { get; }
        public InMemoryDao(AppSettings appSettings, IServiceScopeFactory services)
        {
            _appSettings = appSettings;
            Services = services;
            OldestDocSearch = DateTime.Today.AddYears(-1);
            Console.WriteLine(OldestDocSearch);
            Itt1Trees = new Dictionary<string, List<Itt1TreeChild>>();
            RefreshLowData();
            RefreshHighData();
            Timer shortTimer = new System.Timers.Timer();
            shortTimer.Elapsed += new ElapsedEventHandler(_RefreshLowData);
            shortTimer.Interval = 300000;
            shortTimer.Enabled = true;
            Timer highTimer = new System.Timers.Timer();
            highTimer.Elapsed += new ElapsedEventHandler(_RefreshHighData);
            highTimer.Interval = 86400000;
            highTimer.Enabled = true;
            Console.WriteLine("------------------------------------------size of list-----------------------------------");
            //using (Stream stream = new MemoryStream())
            //{
            //    IFormatter formatter = new BinaryFormatter();

            //    formatter.Serialize(stream, OitmList);
            //    Console.WriteLine("OITMLIST: "+ stream.Length);

            //    formatter.Serialize(stream, OpenPor1StructWithConvertedQtyList);
            //    Console.WriteLine("OpenPor1StructWithConvertedQtyList: " + stream.Length);

            //    formatter.Serialize(stream, OpenPrq1StructWithConvertedQtyList);
            //    Console.WriteLine("OpenPrq1StructWithConvertedQtyList: " + stream.Length);

            //    formatter.Serialize(stream, Rdr1StructList);
            //    Console.WriteLine("Rdr1StructList: " + stream.Length);

            //    formatter.Serialize(stream, Itt1Trees);
            //    Console.WriteLine("Itt1Trees: " + stream.Length);
            //}
        }

        public List<DocLineStruct> GetOpenPor1()
        {
            return OpenPrq1StructWithConvertedQtyList;
        }
        public List<DocLineStruct> GetOpenPrq1()
        {
            return OpenPrq1StructWithConvertedQtyList;
        }
        public List<DocLineStruct> GetOpenRdr1()
        {
            return Rdr1StructList;
        }

        public List<Oitm> GetOitmList()
        {
            return OitmList;
        }

        internal void _RefreshLowData(object source, ElapsedEventArgs e)
        {
            RefreshLowData();
        }
        internal void _RefreshHighData(object source, ElapsedEventArgs e)
        {
            RefreshHighData();
        }
        public void RefreshLowData()
        {
            RefreshOitm();
            List<Task> tasks = new List<Task>();

            tasks.Add(Task.Factory.StartNew(() => RefreshOpor()));
            tasks.Add(Task.Factory.StartNew(() => RefreshOprq()));
            tasks.Add(Task.Factory.StartNew(() => RefreshOrdr()));

            Task.WaitAll(tasks.ToArray());
        
        }
        public void RefreshOitm()
        {
            using SapContext context = new SapContext(connectionString: _appSettings.ConnectionStrings.EBSU_API);
            Debug.WriteLine("refreshing data");
            Debug.WriteLine("refreshing data oitm");
            OitmList = context.Oitms.ToList();
            ValidItemCodeList = OitmList.Select(x => x.ItemCode).ToList();
        }

        internal void RefreshOpor()
        {
            using SapContext context = new SapContext(connectionString: _appSettings.ConnectionStrings.EBSU_API);

            Debug.WriteLine("refreshing data opor");
            var oporList = context.Opors;


            var por1List = context.Por1s.Where(x => x.LineStatus == "O");
            Debug.WriteLine("refreshing data por1 struct");
            OpenPor1StructWithConvertedQtyList = por1List.Join(oporList, por1 => por1.DocEntry, opor => opor.DocEntry, (por1, opor) => new { por1.DocEntry, por1.UomEntry, por1.LineNum, opor.DocDate, por1.ShipDate, por1.ItemCode, opor.NumAtCard, por1.OpenQty, por1.Quantity, por1.WhsCode, opor.DocNum, por1.LineStatus, por1.Dscription }).Select(x => new DocLineStruct() { DocEntry = x.DocEntry, UomEntry = x.UomEntry, ItemName = x.Dscription, LineStatus = x.LineStatus, WhsCode = x.WhsCode, LineNum = x.LineNum, DocNum = x.DocNum, NumAtCard = x.NumAtCard, StartDate = x.DocDate, ShipDate = x.ShipDate, ItemCode = x.ItemCode, OpenQty = Convert.ToDecimal(x.OpenQty), Quantity = Convert.ToDecimal(x.Quantity) }).ToList();
            OpenPor1StructWithConvertedQtyList = OpenPor1StructWithConvertedQtyList.Where(x => x.StartDate > OldestDocSearch).ToList();
            for (int i = 0; i < OpenPor1StructWithConvertedQtyList.Count; i++)
            {
                var current = OpenPor1StructWithConvertedQtyList[i];
                var item = OitmList.Find(x => x.ItemCode == current.ItemCode);
                var currentUom = current.UomEntry;
                var convertUom = item.UgpEntry;
                current.UomEntry = item.UgpEntry;
                current.OpenQty = ConvertBaseUomToAltUom(current.OpenQty, Convert.ToInt32(convertUom), Convert.ToInt32(currentUom));
                current.Quantity = ConvertBaseUomToAltUom(current.Quantity, Convert.ToInt32(convertUom), Convert.ToInt32(currentUom));

            }

            

            Debug.WriteLine("DONE refreshing data  por1 struct");
        }

        internal decimal ConvertBaseUomToAltUom(decimal quantity, int ugpEntry, int uomEntry)
        {
            using (var scope = Services.CreateScope())
            {
                var myScopedService = scope.ServiceProvider.GetRequiredService<IUgp1Service>();
                return myScopedService.ConvertBaseUomToAltUom(quantity, ugpEntry, uomEntry);
            }
        }
        internal void RefreshOprq()
        {
            using SapContext context = new SapContext(connectionString: _appSettings.ConnectionStrings.EBSU_API);
            Debug.WriteLine("refreshing data orpq");
            var oprqList = context.Oprqs;
            var prq1List = context.Prq1s.Where(x => x.LineStatus == "O");
            OpenPrq1StructWithConvertedQtyList = prq1List.Join(oprqList, prq1 => prq1.DocEntry, oprq => oprq.DocEntry, (prq1, oprq) => new { prq1.DocEntry, prq1.UomEntry, prq1.LineNum, oprq.DocDate, prq1.ShipDate, prq1.ItemCode, oprq.ReqDate, oprq.NumAtCard, prq1.OpenQty, prq1.Quantity, prq1.WhsCode, oprq.DocNum, prq1.LineStatus, prq1.Dscription }).Select(x => new DocLineStruct() { DocEntry = x.DocEntry, UomEntry = x.UomEntry, ItemName = x.Dscription, LineStatus = x.LineStatus, ReqDate = x.ReqDate, WhsCode = x.WhsCode, LineNum = x.LineNum, DocNum = x.DocNum, NumAtCard = x.NumAtCard, StartDate = x.DocDate, ShipDate = x.ShipDate, ItemCode = x.ItemCode, OpenQty = Convert.ToDecimal(x.OpenQty), Quantity = Convert.ToDecimal(x.Quantity) }).ToList();
            OpenPrq1StructWithConvertedQtyList = OpenPrq1StructWithConvertedQtyList.Where(x => x.StartDate > OldestDocSearch).ToList();
            for (int i = 0; i < OpenPrq1StructWithConvertedQtyList.Count; i++)
            {
                var current = OpenPrq1StructWithConvertedQtyList[i];
                var item = OitmList.Find(x => x.ItemCode == current.ItemCode);
                var currentUom = current.UomEntry;
                var convertUom = item.UgpEntry;
                current.UomEntry = item.UgpEntry;
                current.OpenQty = ConvertBaseUomToAltUom(current.OpenQty, Convert.ToInt32(convertUom), Convert.ToInt32(currentUom));
                current.Quantity = ConvertBaseUomToAltUom(current.Quantity, Convert.ToInt32(convertUom), Convert.ToInt32(currentUom));

            }
            Debug.WriteLine("DONE refreshing data orpq");
        }

        internal void RefreshOrdr()
        {
            using SapContext context = new SapContext(connectionString:_appSettings.ConnectionStrings.EBSU_API);
            Debug.WriteLine("refreshing data ordr");
            var rdr1List = context.Rdr1s;
            var ordrList = context.Ordrs;
            Debug.WriteLine("refreshing data rdr1struct");
            Rdr1StructList = rdr1List.Join(ordrList, rdr1 => rdr1.DocEntry, ordr => ordr.DocEntry, (rdr1, ordr) => new { rdr1.DocEntry, rdr1.LineNum, ordr.DocDate, rdr1.ShipDate, rdr1.ItemCode, ordr.NumAtCard, rdr1.OpenQty, rdr1.Quantity, rdr1.WhsCode, ordr.DocNum, rdr1.LineStatus, rdr1.UomEntry, rdr1.Dscription }).Select(x => new DocLineStruct() { DocEntry = x.DocEntry, UomEntry = x.UomEntry, LineStatus = x.LineStatus, ItemName = x.Dscription, WhsCode = x.WhsCode, LineNum = x.LineNum, DocNum = x.DocNum, NumAtCard = x.NumAtCard, StartDate = x.DocDate, ShipDate = x.ShipDate, ItemCode = x.ItemCode, OpenQty = Convert.ToDecimal(x.OpenQty), Quantity = Convert.ToDecimal(x.Quantity) }).ToList();
            Rdr1StructList = Rdr1StructList.Where(x => x.StartDate > OldestDocSearch).ToList();
            
            Debug.WriteLine("DONE refreshing data rdr1struct");
        }

        internal void RefreshHighData()
        {
            RefreshBom();



        }

        internal void RefreshBom()
        {
            using SapContext context = new SapContext(connectionString: _appSettings.ConnectionStrings.EBSU_API);

            var itt1List = context.Itt1s.Where(x => ValidItemCodeList.Contains(x.Code) && ValidItemCodeList.Contains(x.Father)).ToList();




            for (int i = 0; i < itt1List.Count; i++)
            {
                if (!Itt1Trees.ContainsKey(itt1List[i].Father))
                    Itt1Trees.Add(itt1List[i].Father, new List<Itt1TreeChild>());
            }
            List<Task> tasks = new List<Task>();
            var locations = new List<string>(Itt1Trees.Keys.ToList());
            int position = 0;
            List<List<string>> partialList = new List<List<string>>();
            int threadItemCount = locations.Count / 14;
            while (locations.Any())
            {
                partialList.Add(locations.Take(threadItemCount).ToList());
                locations = locations.Skip(threadItemCount).ToList();
            }
            foreach (var list in partialList)
            {
                position++;
                var currentPosition = position;
                tasks.Add(Task.Factory.StartNew(() =>
                {
                    Debug.WriteLine(currentPosition + " ; tree task builder started");
                    for (int i = 0; i < list.Count; i++)
                    {

                        string currentFather = list[i];
                        Itt1Trees[currentFather].AddRange(GetBomOfItem(currentFather));
                    }
                    Debug.WriteLine(currentPosition + " ; tree task builder ended");
                }));
            }

            Task.WaitAll(tasks.ToArray());
        }

        public List<Itt1TreeChild> GetBomOfItem(string father)
        {
            List<Itt1TreeChild> bom = new List<Itt1TreeChild>();
            InsertItemWithQtyInBom(father,1,bom);
            return bom;
        }
        internal void InsertItemWithQtyInBom(string itemCode,Decimal qty, List<Itt1TreeChild> bom)
        {
            using SapContext context = new SapContext(connectionString: _appSettings.ConnectionStrings.EBSU_API);
            var itt1Children = context.Itt1s.Where(x => x.Father == itemCode).ToList();
            if (itt1Children.Any())
            {
                
                for (int i=0;i<itt1Children.Count; i++)
                {
                    bom.Add(new Itt1TreeChild()
                        { ItemCode = itt1Children[i].Code, Quantity = Convert.ToDecimal(itt1Children[i].Quantity * qty),ItemName = OitmList.Find(x=>x.ItemCode==itt1Children[i].Code)?.ItemName});
                    InsertItemWithQtyInBom(itt1Children[i].Code,Convert.ToDecimal(itt1Children[i].Quantity)*qty,bom);
                }
            }

        }

        public List<Itt1TreeChild> GetItt1TreeWithFather(string father)
        {
            if(Itt1Trees.ContainsKey(father))
                return Itt1Trees[father];
            return null;


        }
    }
}
