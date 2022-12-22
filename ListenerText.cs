using System;

namespace RetroEngine
{
    public class ListenerText<T>: Text
    {
        Action<T>? broadcaster;

        public void Listen(ref Action<T> broadcaster)
        {
            this.broadcaster = broadcaster;
            broadcaster += SetValue;
        }

        void SetValue(T value)
        {
            Console.WriteLine($"updating text {value}");
            Value = value.ToString();
        }

        protected override void OnEnabledChanged(object sender, EventArgs args)
        {
            if(Enabled == false && broadcaster != null)
                broadcaster -= SetValue;

            base.OnEnabledChanged(sender, args);
        }
    }
}