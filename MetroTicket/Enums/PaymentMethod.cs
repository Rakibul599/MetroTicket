using System.ComponentModel.DataAnnotations;

namespace MetroTicket.Enums;

public enum PaymentMethod
{
    [Display(Name = "bKash", Description = "মোবাইল ব্যাংকিং")]
    Bkash = 10,

    [Display(Name = "Nagad", Description = "মোবাইল ব্যাংকিং")]
    Nagad = 20
}