using EBSUStandardLibrary.MDL.StockTransferEntities;

namespace EBSU_API.Services.Interface
{
    public interface IExceptionService
    {
        List<ExceptionErrorDTO> GetAllException();
        bool AddNewException(ExceptionErrorDTO exception);
    }
}
