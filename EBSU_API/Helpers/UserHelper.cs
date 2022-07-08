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
            if(userHistory.Definition.Length>250)
                userHistory.Definition = userHistory.Definition.Substring(0, 230);
            context.UserHistories.Add(userHistory);
            context.SaveChanges();
        }
    }
}
