using System;
using System.Collections.Generic;

namespace exam {
    // общий интерфейс для всех продуктов
    public interface IProduct {
        void Execute();
    }

    // конкретные реализации
    public class ProductA : IProduct {
        public void Execute() {
            Console.WriteLine("product A работает");
        }
    }

    public class ProductB : IProduct {
        public void Execute() {
            Console.WriteLine("product B работает");
        }
    }

    // фабрика
    public class ProductFactory {
        // способы создания продукта
        private readonly Dictionary<string, Func<IProduct>> creators =
            new Dictionary<string, Func<IProduct>>(StringComparer.OrdinalIgnoreCase) {
                { "A", () => new ProductA() },
                { "B", () => new ProductB() }
            };

        // создаем продукт по типу
        public IProduct Create(string type) {
            // если тип не найден — ошибка
            if (!creators.ContainsKey(type))
                throw new Exception($"тип продукта '{type}' не поддерживается");

            return creators[type]();
        }

        // добавляем новый тип без изменения фабрики
        public void Register(string type, Func<IProduct> creator) {
            creators[type] = creator;
        }
    }

    class Program
    {
            public static void Main(string[] args) {
            var factory = new ProductFactory();

            // обычное использование
            var a = factory.Create("A");
            a.Execute();

            var b = factory.Create("B");
            b.Execute();

            // расширение без изменения существующего кода
            factory.Register("C", () => new ProductC());

            var c = factory.Create("C");
            c.Execute();
        }
    }

    // новый продукт, добавлен отдельно
    public class ProductC : IProduct {
        public void Execute() {
            Console.WriteLine("product C работает");
        }
    }
}
