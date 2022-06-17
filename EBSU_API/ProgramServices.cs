

using EBSU_API.Helpers;
using EBSU_API.Services;
using EBSU_API.Services.Interface;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.DocLinesServices;
using EBSU_API.Services.SapDocServices.DocLinesServices.Interface;
using EBSU_API.Services.SapDocServices.Interface;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.Services;
using EBSUStandardLibrary.Services.Interface;
using EBSUStandardLibrary.Services.SapReadServices.FactoryStructure;
using EBSUStandardLibrary.Services.SapReadServices.FactoryStructure.Interface;
using EBSUStandardLibrary.Services.SapReadServices.Item;
using EBSUStandardLibrary.Services.SapReadServices.Item.Interface;
using EBSUStandardLibrary.Services.SapReadServices.ProductionOrders;
using EBSUStandardLibrary.Services.SapReadServices.ProductionOrders.Interface;

namespace EBSU_API
{
    public class ProgramServices
    {
        internal static void Add(WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IObinService, ObinService>();
            builder.Services.AddScoped<IOwhsService, OwhsService>();
            builder.Services.AddScoped<IOuomService, OuomService>();
            builder.Services.AddScoped<IOittService, OittService>();
            builder.Services.AddScoped<IOrcjService, OrcjService>();
            builder.Services.AddScoped<IUgp1Service, Ugp1Service>();
            builder.Services.AddScoped<IWor4Service, Wor4Service>();


            //////
            builder.Services.AddScoped<IStockTransferLineService, StockTransferLineService>();
            builder.Services.AddScoped<IDocumentLineService, DocumentLineService>();
            builder.Services.AddScoped<IProductionOrdersLineService, ProductionOrdersLineService>();
            builder.Services.AddScoped<IPackageService, PackageService>();
            builder.Services.AddScoped<IInventoryCountingService, InventoryCountingService>();

            //////
            builder.Services.AddScoped<IProductionOrdersService, ProductionOrdersService>();
            builder.Services.AddScoped<IDocumentService, DocumentService>();
            builder.Services.AddScoped<IStockTransferService, StockTransferService>();
            builder.Services.AddScoped<IBarcodeService, BarcodeService>();

            /////
            //builder.Services.AddScoped<IAchatAutomatiseService, AchatAutomatiseService>();
            builder.Services.AddScoped<INestingService, NestingService>();
            //builder.Services.AddScoped<IHistoryService, HistoryService>();
            //builder.Services.AddScoped<ITransferAndroidService, TransferAndroidService>();



            //
            builder.Services.AddScoped<ICompanyService, CompanyService>();
            builder.Services.AddSingleton<ConnectionFactory>();
        }
    }
}
