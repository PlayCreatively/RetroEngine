using System;

namespace RetroEngine
{
	public class ListenerText<T>: Text
	{
		Event<T> broadcaster;

		public void Listen(in Event<T> broadcaster)
		{
			this.broadcaster = broadcaster;
			this.broadcaster.Subscribe(SetValue);
		}

		void SetValue(T value)
		{
			Console.WriteLine($"updating text {value}");
			Value = value.ToString();
		}

		protected override void OnEnabledChanged(object sender, EventArgs args)
		{
			if (Enabled == false && broadcaster != null)
				broadcaster.Unsubscribe(SetValue);

			base.OnEnabledChanged(sender, args);
		}
	}
}