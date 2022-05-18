using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.Models.SapModelsStruct;
using SAPbobsCOM;

namespace EBSU_API.Services.Interface
{
    public interface INestingService
    {
        void AddOporReleaseQtyForSaw(AddProductionQtyDto doc);
        int CreateWorkOrderAfterNestingCreation(GenerateProductionOrdersDto generateDto);
        void CreateNesting(GenerateNestingDTO dto);
        void ReleaseNesting(int docEntry);
        void CompleteNesting(int docEntry);
    }
}
