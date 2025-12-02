using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using LibraryManager.Enums;

public class LibraryItem
{
    public int ID {get; private set; }
    public string Title {get; private set; }
    public LibraryItemType Type {get; private set; }
    public ItemStatus Status {get; }
    public LibraryItem(int id, string title, LibraryItemType type, ItemStatus status)
    {
        ID = id;
        Title = title;
        Type = type;
        Status = status;
    }
}
//Checkout and Return is handled in the item status class
//To-Do Needs to display confirmation in program file
public class ItemStatus
{

    public bool IsCheckedOut {get; private set; }
    public bool HasEverBeenCheckedOut {get; private set;}
    public DateTime CheckedOutOn {get; private set; }
    public DateTime DueOn {get; private set; }
    public DateTime? ReturnedOn {get; private set; }

    public int LoanDays {get; }
    public decimal LateFeePerDay {get; }

    public ItemStatus(LibraryItemType type)
    {
        int loanDays = 21;
        decimal lateFeePerDay = 0.1m;
        if (type is LibraryItemType.EBook)
        {
            loanDays = 14;
            lateFeePerDay = 0;
        }
        else if (type is LibraryItemType.CD)
        {
            loanDays = 14;
            lateFeePerDay = 0.25m;
        }
        else if (type is LibraryItemType.DVD)
        {
            loanDays = 7;
            lateFeePerDay = 0.5m;
        }
        else if (type is LibraryItemType.NewspaperMagazine)
        {
            loanDays = 3;
        }
        else if (type is LibraryItemType.VideoGame)
        {
            loanDays = 7;
            lateFeePerDay = 1;
        }

        LoanDays = loanDays;
        LateFeePerDay = lateFeePerDay;
    }
    public void Checkout()
    {
        if (IsCheckedOut == false)
        {
        HasEverBeenCheckedOut = true;
        IsCheckedOut = true;
        CheckedOutOn = DateTime.Today;
        DueOn = CheckedOutOn.AddDays(LoanDays); 
        ReturnedOn = null;
        }
    }
    public void Return()
    {
        if (IsCheckedOut == true && HasEverBeenCheckedOut == true && ReturnedOn == null)
        {
            IsCheckedOut = false;
            ReturnedOn = DateTime.Today;
        }
    }
    public int GetDaysLate()
    {
        DateTime EndDate;
        if (ReturnedOn is not null)
        {
            EndDate = ReturnedOn.Value;
        }
        else
        {
            EndDate = DateTime.Today;
        }

        if (HasEverBeenCheckedOut == true)
        {
            TimeSpan DifferenceInDays = EndDate - DueOn;
            int DaysLate = DifferenceInDays.Days;   
            
            if (DaysLate > 0)
            {
                return DaysLate;
            }
            else
            {
                return 0;
            }       
        }
        else
        {
            return 0;
        }

    }
    public decimal CalculateLateFee()
    {
        return GetDaysLate() * LateFeePerDay;
    }
    public void RestoreCheckoutItem(DateTime checkedOutOn, DateTime dueOn)
    {
        CheckedOutOn = checkedOutOn; 
        DueOn = dueOn; 
        HasEverBeenCheckedOut = true;
        IsCheckedOut = true;
        ReturnedOn = null;
    }

}