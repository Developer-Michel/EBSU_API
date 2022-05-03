using EBSU_API.Models.SapModelsStruct;
using EBSUStandardLibrary.MDL.SapModel.DocLineModel;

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
    }
}
