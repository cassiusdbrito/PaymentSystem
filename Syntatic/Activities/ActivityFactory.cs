using System.Diagnostics;

namespace PaymentSystem.Syntatic.Activities
{
    public class ActivityFactory 
    {
        private readonly ActivitySource _source;

        public ActivityFactory(ActivitySource source)
        {
            _source = source;
        }

        public Activity? StartInternal(string name)
        {
            return _source.StartActivity(name, ActivityKind.Internal);
        }

        public Activity? StartConsumer(string name, ActivityContext parent)
        {
            return _source.StartActivity(
                name,
                ActivityKind.Consumer,
                parent);
        }
    }
}
