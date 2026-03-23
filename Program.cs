using System;
using System.Collections.Generic;

namespace ChatMediatorExample
{
    // Інтерфейс посередника
    interface IChatMediator
    {
        void SendMessage(string message, User user, string toUser);
        void AddUser(User user);
    }

    // Конкретний посередник
    class ChatMediator : IChatMediator
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public void SendMessage(string message, User user, string toUser)
        {
            foreach (var u in users)
            {
                if (u.Name == toUser)
                {
                    u.Receive(message, user.Name);
                    return;
                }
            }

            Console.WriteLine("Користувача не знайдено.");
        }
    }

    // Абстрактний учасник чату
    abstract class User
    {
        protected IChatMediator mediator;
        public string Name { get; set; }

        public User(IChatMediator mediator, string name)
        {
            this.mediator = mediator;
            Name = name;
        }

        public abstract void Send(string message, string toUser);
        public abstract void Receive(string message, string fromUser);
    }

    // Конкретний користувач
    class ChatUser : User
    {
        public ChatUser(IChatMediator mediator, string name) : base(mediator, name) { }

        public override void Send(string message, string toUser)
        {
            Console.WriteLine($"{Name} надсилає {toUser}: {message}");
            mediator.SendMessage(message, this, toUser);
        }

        public override void Receive(string message, string fromUser)
        {
            Console.WriteLine($"{Name} отримав від {fromUser}: {message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IChatMediator mediator = new ChatMediator();

            ChatUser user1 = new ChatUser(mediator, "Ігор");
            ChatUser user2 = new ChatUser(mediator, "Олена");
            ChatUser user3 = new ChatUser(mediator, "Андрій");

            mediator.AddUser(user1);
            mediator.AddUser(user2);
            mediator.AddUser(user3);

            user1.Send("Привіт!", "Олена");
            user2.Send("Привіт, Ігор!", "Ігор");
            user3.Send("Як справи?", "Ігор");

            Console.ReadLine();
        }
    }
}