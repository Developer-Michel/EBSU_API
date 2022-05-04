
using EBSUStandardLibrary.MDL.SapModel.DocLineModel;
using EBSUStandardLibrary.Models.SapModels;
using EBSUStandardLibrary.Models.SapModelsStruct;

namespace EBSU_API.DAO
{
    public interface IInmemoryDao
    {
        void RefreshLowData();
        void RefreshOitm();
        List<Itt1TreeChild> GetItt1TreeWithFather(string father);
        List<DocLineStruct> GetOpenPor1();
        List<Itt1TreeChild> GetBomOfItem(string father);
        List<DocLineStruct> GetOpenPrq1();
        List<DocLineStruct> GetOpenRdr1();
        List<Oitm> GetOitmList();
    }
}
