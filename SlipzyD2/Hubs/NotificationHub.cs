
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.SignalR;

//namespace SlipzyD2.Hubs
//{
//    [Authorize]
//    public class NotificationHub : Hub
//    {
//        public override async Task OnConnectedAsync()
//        {
//            var userId = Context.UserIdentifier;

//            if (!string.IsNullOrWhiteSpace(userId))
//            {
//                await Groups.AddToGroupAsync(
//                    Context.ConnectionId,
//                    $"user-{userId}");
//            }

//            await base.OnConnectedAsync();
//        }
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SlipzyD2.Repositories.Interfaces;

namespace SlipzyD2.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        private readonly IWarrantiesRepository _warrantiesRepository;

        public NotificationHub(
            IWarrantiesRepository warrantiesRepository)
        {
            _warrantiesRepository = warrantiesRepository;
        }

        public async Task CheckWarrantyNotifications()
        {
            var userId = Context.UserIdentifier;

            if (string.IsNullOrEmpty(userId))
                return;

            var records =
                await _warrantiesRepository
                    .GetWarrantyRecordsAsync(userId);

            var today = DateTime.Today;

            var upcomingWarranties = records
                .Where(w =>
                    w.WarrantyExpiry.HasValue &&
                    (w.WarrantyExpiry.Value.Date - today).Days >= 0 &&
                    (w.WarrantyExpiry.Value.Date - today).Days <= 7)
                .ToList();

            foreach (var warranty in upcomingWarranties)
            {
                int daysLeft =
                    (warranty.WarrantyExpiry!.Value.Date - today).Days;

                string productName =
                    string.IsNullOrWhiteSpace(warranty.ProductNames)
                    ? warranty.StoreName
                    : warranty.ProductNames;

                string message =
                    $"{productName} warranty expires in " +
                    $"{daysLeft} days " +
                    $"({warranty.WarrantyExpiry.Value:dd MMM yyyy}).";

                await Clients.Caller.SendAsync(
                    "ReceiveNotification",
                    new
                    {
                        title = "Warranty Reminder",
                        message = message,
                        key = $"{warranty.PurchaseId}-{warranty.WarrantyExpiry.Value:yyyyMMdd}"
                    });
            }
        }
    }
}
