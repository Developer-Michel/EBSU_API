using EBSU_API.Controllers;
using EBSU_API.DAO;
using EBSU_API.Helpers;
using EBSU_API.Services;
using EBSU_API.Services.Interface;

namespace EBSU_API
{
    public class ProgramServices
    {
        internal static void Add(WebApplicationBuilder builder)
        {
            builder.Services.AddTransient<IAchatAutomatiseService, AchatAutomatiseService>();
            builder.Services.AddTransient<IConversionService, ConversionService>();
            builder.Services.AddTransient<IFloorFeedBackService, FloorFeedBackService>();
            builder.Services.AddTransient<IHistoryService, HistoryService>();
            builder.Services.AddTransient<ISAPAchatAutomatiseSerivce, SAPAchatAutomatiseService>();
            builder.Services.AddTransient<ITransferAndroidService, TransferAndroidService>();
            builder.Services.AddTransient<IFloorFeedBackService, FloorFeedBackService>();
            builder.Services.AddTransient<IFloorFeedBackService, FloorFeedBackService>();




            builder.Services.AddSingleton<ConnectionFactory>();
            builder.Services.AddSingleton<IInmemoryDao, InMemoryDao>();
        }
    }
}
