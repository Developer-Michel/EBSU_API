using System.Diagnostics;
using EBSU_API.Models;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Models.DataWareHouseModels;

namespace EBSU_API.Helpers
{
    public class UserHelper
    {
        public static void SaveUserAction(UserHistory userHistory)
        {
            using DWHContext context = new DWHContext();
            userHistory.ActionName = new System.Diagnostics.StackTrace().GetFrame(1).GetMethod().Name;
            context.UserHistories.Add(userHistory);
            context.SaveChanges();
        }
    }
}
