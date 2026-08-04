namespace PaymentSystem.Domain.ValueObjects
{
    public class Status
    {
        public string Value { get; init; }

        public Status(string value) 
        { 
            Value = value;
        }

        public static Status Received() => new Status("Received");

        public static Status InProgress() => new Status("In Progress");

        public static Status Completed() => new Status("Completed");

        public static Status Failed() => new Status("Failed");

        public static Status Cancelled() => new Status("Cancelled");

        public static Status Validated() => new Status("Validated");

        public static Status Invalid() => new Status("Invalid");
    }
}
