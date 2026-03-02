using System;
using System.Collections.Generic;
using System.Linq;

namespace PatternsDemo
{
    // ================= COMMAND =================

    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class Light
    {
        public void On() => Console.WriteLine("Light ON");
        public void Off() => Console.WriteLine("Light OFF");
    }

    public class TV
    {
        public void On() => Console.WriteLine("TV ON");
        public void Off() => Console.WriteLine("TV OFF");
    }

    public class LightOnCommand : ICommand
    {
        private Light _light;
        public LightOnCommand(Light light) => _light = light;

        public void Execute() => _light.On();
        public void Undo() => _light.Off();
    }

    public class TVOnCommand : ICommand
    {
        private TV _tv;
        public TVOnCommand(TV tv) => _tv = tv;

        public void Execute() => _tv.On();
        public void Undo() => _tv.Off();
    }

    public class MacroCommand : ICommand
    {
        private ICommand[] _commands;
        public MacroCommand(ICommand[] commands) => _commands = commands;

        public void Execute()
        {
            foreach (var command in _commands)
                command.Execute();
        }

        public void Undo()
        {
            foreach (var command in _commands.Reverse())
                command.Undo();
        }
    }

    public class RemoteControl
    {
        private ICommand _lastCommand;

        public void SetCommand(ICommand command)
        {
            _lastCommand = command;
        }

        public void PressButton()
        {
            if (_lastCommand == null)
                Console.WriteLine("No command assigned!");
            else
                _lastCommand.Execute();
        }

        public void PressUndo()
        {
            _lastCommand?.Undo();
        }
    }

    // ================= TEMPLATE METHOD =================

    public abstract class ReportGenerator
    {
        public void GenerateReport()
        {
            FetchData();
            FormatData();
            CreateHeader();
            SaveReport();
        }

        protected virtual void FetchData()
        {
            Console.WriteLine("Fetching data...");
        }

        protected abstract void FormatData();
        protected abstract void CreateHeader();

        protected virtual void SaveReport()
        {
            Console.WriteLine("Saving report...");
        }
    }

    public class PdfReport : ReportGenerator
    {
        protected override void FormatData()
        {
            Console.WriteLine("Formatting PDF data");
        }

        protected override void CreateHeader()
        {
            Console.WriteLine("Creating PDF header");
        }
    }

    public class ExcelReport : ReportGenerator
    {
        protected override void FormatData()
        {
            Console.WriteLine("Formatting Excel data");
        }

        protected override void CreateHeader()
        {
            Console.WriteLine("Creating Excel header");
        }

        protected override void SaveReport()
        {
            Console.WriteLine("Saving Excel file (.xlsx)");
        }
    }

    // ================= MEDIATOR =================

    public interface IMediator
    {
        void SendMessage(string message, IUser user, string channel);
        void AddUser(IUser user, string channel);
    }

    public interface IUser
    {
        string Name { get; }
        void Send(string message, string channel);
        void Receive(string message);
    }

    public class ChatMediator : IMediator
    {
        private Dictionary<string, List<IUser>> _channels = new Dictionary<string, List<IUser>>();

        public void AddUser(IUser user, string channel)
        {
            if (!_channels.ContainsKey(channel))
                _channels[channel] = new List<IUser>();

            _channels[channel].Add(user);
            Console.WriteLine(user.Name + " joined channel " + channel);
        }

        public void SendMessage(string message, IUser sender, string channel)
        {
            if (!_channels.ContainsKey(channel))
            {
                Console.WriteLine("Channel does not exist!");
                return;
            }

            foreach (var user in _channels[channel])
            {
                if (user != sender)
                    user.Receive(sender.Name + ": " + message);
            }
        }
    }

    public class User : IUser
    {
        private IMediator _mediator;
        public string Name { get; }

        public User(string name, IMediator mediator)
        {
            Name = name;
            _mediator = mediator;
        }

        public void Send(string message, string channel)
        {
            _mediator.SendMessage(message, this, channel);
        }

        public void Receive(string message)
        {
            Console.WriteLine(Name + " received -> " + message);
        }
    }

    // ================= MAIN =================

    class Program
    {
        static void Main()
        {
            Console.WriteLine("===== COMMAND =====");

            var light = new Light();
            var tv = new TV();
            var remote = new RemoteControl();

            var lightOn = new LightOnCommand(light);
            var tvOn = new TVOnCommand(tv);

            remote.SetCommand(lightOn);
            remote.PressButton();
            remote.PressUndo();

            var macro = new MacroCommand(new ICommand[] { lightOn, tvOn });
            remote.SetCommand(macro);
            remote.PressButton();

            Console.WriteLine("\n===== TEMPLATE METHOD =====");

            ReportGenerator pdf = new PdfReport();
            pdf.GenerateReport();

            ReportGenerator excel = new ExcelReport();
            excel.GenerateReport();

            Console.WriteLine("\n===== MEDIATOR =====");

            IMediator mediator = new ChatMediator();

            var user1 = new User("Maksat", mediator);
            var user2 = new User("Ali", mediator);

            mediator.AddUser(user1, "General");
            mediator.AddUser(user2, "General");

            user1.Send("Hello!", "General");
        }
    }
}
