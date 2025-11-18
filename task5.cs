using System;

namespace Workshop04
{
    // Enum for Weekday/Weekend
    public enum DayType
    {
        Weekday,
        Weekend
    }

    //  Record for Book
    public record Book(string title, string author, double price);
}
