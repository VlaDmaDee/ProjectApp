using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectApp.DataModel.Enums;
public enum OrderStatus {
    New,
    Processing,
    Picking,
    Packed,
    Shipped,
    Delivered,
    Cancelled
}
