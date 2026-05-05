using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_Turchanova
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
                PhoneBook phoneBook = new PhoneBook();

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== ЗАПИСНАЯ КНИЖКА ===");
                    Console.WriteLine("1. Добавить контакт");
                    Console.WriteLine("2. Удалить контакт");
                    Console.WriteLine("3. Поиск по фамилии");
                    Console.WriteLine("4. Поиск по номеру телефона");
                    Console.WriteLine("5. Показать все контакты");
                    Console.WriteLine("6. Выход");
                    Console.Write("Выберите действие: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            phoneBook.AddContact();
                            break;
                        case "2":
                            phoneBook.RemoveContact();
                            break;
                        case "3":
                            phoneBook.SearchByName();
                            break;
                        case "4":
                            phoneBook.SearchByPhone();
                            break;
                        case "5":
                            phoneBook.ShowAllContacts();
                            break;
                        case "6":
                            return;
                        default:
                            Console.WriteLine("Неверный выбор! Нажмите любую клавишу...");
                            Console.ReadKey();
                            break;
                    }
                }
            }
        }

        class PhoneBook
        {
            private Hashtable phoneBook;
            private Hashtable reversePhoneBook;

            public PhoneBook()
            {
                phoneBook = new Hashtable();
                reversePhoneBook = new Hashtable();
            }

            public void AddContact()
            {
                Console.Clear();
                Console.WriteLine("=== ДОБАВЛЕНИЕ КОНТАКТА ===");

                Console.Write("Введите фамилию: ");
                string lastName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(lastName))
                {
                    Console.WriteLine("Фамилия не может быть пустой!");
                    return;
                }

                Console.Write("Введите номер телефона: ");
                string phoneNumber = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    Console.WriteLine("Номер телефона не может быть пустым!");
                    return;
                }

                if (phoneBook.ContainsKey(lastName))
                {
                    Console.WriteLine($"Контакт с фамилией '{lastName}' уже существует!");
                    Console.Write("Хотите обновить номер? (y/n): ");
                    if (Console.ReadLine().ToLower() == "y")
                    {
                        string oldPhone = phoneBook[lastName].ToString();
                        phoneBook[lastName] = phoneNumber;
                        reversePhoneBook.Remove(oldPhone);
                        reversePhoneBook[phoneNumber] = lastName;
                        Console.WriteLine("Номер телефона обновлен!");
                    }
                }
                else if (reversePhoneBook.ContainsKey(phoneNumber))
                {
                    Console.WriteLine($"Номер телефона '{phoneNumber}' уже принадлежит другому контакту!");
                }
                else
                {
                    phoneBook[lastName] = phoneNumber;
                    reversePhoneBook[phoneNumber] = lastName;
                    Console.WriteLine("Контакт успешно добавлен!");
                }

                Console.ReadKey();
            }

            public void RemoveContact()
            {
                Console.Clear();
                Console.WriteLine("=== УДАЛЕНИЕ КОНТАКТА ===");
                Console.Write("Введите фамилию для удаления: ");
                string lastName = Console.ReadLine();

                if (phoneBook.ContainsKey(lastName))
                {
                    string phoneNumber = phoneBook[lastName].ToString();
                    phoneBook.Remove(lastName);
                    reversePhoneBook.Remove(phoneNumber);
                    Console.WriteLine($"Контакт '{lastName}' успешно удален!");
                }
                else
                {
                    Console.WriteLine($"Контакт с фамилией '{lastName}' не найден!");
                }

                Console.ReadKey();
            }

            public void SearchByName()
            {
                Console.Clear();
                Console.WriteLine("=== ПОИСК ПО ФАМИЛИИ ===");
                Console.Write("Введите фамилию: ");
                string lastName = Console.ReadLine();

                if (phoneBook.ContainsKey(lastName))
                {
                    string phoneNumber = phoneBook[lastName].ToString();
                    Console.WriteLine($"\nРезультат поиска:");
                    Console.WriteLine($"Фамилия: {lastName}");
                    Console.WriteLine($"Телефон: {phoneNumber}");
                }
                else
                {
                    Console.WriteLine($"Контакт с фамилией '{lastName}' не найден!");
                }
                Console.ReadKey();
            }
            public void SearchByPhone()
            {
                Console.Clear();
                Console.WriteLine("=== ПОИСК ПО НОМЕРУ ТЕЛЕФОНА ===");
                Console.Write("Введите номер телефона: ");
                string phoneNumber = Console.ReadLine();

                if (reversePhoneBook.ContainsKey(phoneNumber))
                {
                    string lastName = reversePhoneBook[phoneNumber].ToString();
                    Console.WriteLine($"\nРезультат поиска:");
                    Console.WriteLine($"Телефон: {phoneNumber}");
                    Console.WriteLine($"Фамилия: {lastName}");
                }
                else
                {
                    Console.WriteLine($"Номер телефона '{phoneNumber}' не найден!");
                }
                Console.ReadKey();
            }

            public void ShowAllContacts()
            {
                Console.Clear();
                Console.WriteLine("=== ВСЕ КОНТАКТЫ ===");

                if (phoneBook.Count == 0)
                {
                    Console.WriteLine("Записная книжка пуста.");
                }
                else
                {
                    Console.WriteLine($"Всего контактов: {phoneBook.Count}\n");
                    Console.WriteLine("Фамилия\t   Номер телефона");
                    Console.WriteLine("--------------------");

                    foreach (string name in phoneBook.Keys)
                    {
                        Console.WriteLine(name + "\t - \t" + phoneBook[name]);
                    }
                }

                Console.ReadKey();
            }
        }
    }


