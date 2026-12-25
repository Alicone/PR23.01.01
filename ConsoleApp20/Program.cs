using System;
using System.Collections.Generic;

internal class Program
{
    static void Main()
    {
        var notes = new List<string>();

        while (true)
        {
            Console.WriteLine("\n1 — Добавить заметку");
            Console.WriteLine("2 — Показать заметки");
            Console.WriteLine("3 — Удалить заметку");
            Console.WriteLine("4 — Найти заметку");
            Console.WriteLine("0 — Выход");
            Console.Write("Выберите действие: ");

            string? command = Console.ReadLine();

            if (command == "1")
    		AddNote(notes);
			if (command == "2")
				ShowNotes(notes);

			if (command == "0")
                break;
			if (command == "3")
				DeleteNote(notes);
<<<<<<< HEAD
			if (command == "1")
				AddNote(notes);

			if (command == "2")
				ShowNotes(notes);
=======
			if (command == "4")
				SearchNotes(notes);
			if (command == "3")
				DeleteNote(notes);

			if (command == "4")
				SearchNotes(notes);
>>>>>>> origin/feature/search-notes

			// ОБРАБОТКА МЕНЮ
		}
	}
<<<<<<< HEAD
	static void ShowNotes(List<string> notes)
	{
		if (notes.Count == 0)
		{
			Console.WriteLine("Список заметок пуст.");
			return;
		}

		for (int i = 0; i < notes.Count; i++)
			Console.WriteLine($"{i + 1}. {notes[i]}");
=======
	static void SearchNotes(List<string> notes)
	{
		Console.Write("Введите текст для поиска: ");
		string? query = Console.ReadLine();

		if (string.IsNullOrWhiteSpace(query))
		{
			Console.WriteLine("Введите непустой текст.");
			return;
		}

		var found = notes.FindAll(note =>
			note.Contains(query, StringComparison.OrdinalIgnoreCase));

		if (found.Count == 0)
		{
			Console.WriteLine("Совпадений нет.");
			return;
		}

		foreach (string note in found)
			Console.WriteLine(note);
>>>>>>> origin/feature/search-notes
	}
	static void AddNote(List<string> notes)
	{
		Console.Write("Введите текст заметки: ");
		string? text = Console.ReadLine();

		if (string.IsNullOrWhiteSpace(text))
		{
			Console.WriteLine("Заметка не может быть пустой.");
			return;
		}

		notes.Add(text);
		Console.WriteLine("Заметка добавлена.");
	}
	static void DeleteNote(List<string> notes)
	{
		if (notes.Count == 0)
		{
			Console.WriteLine("Список заметок пуст.");
			return;
		}

		ShowNotes(notes);
		Console.Write("Номер заметки для удаления: ");

		if (int.TryParse(Console.ReadLine(), out int number) &&
			number >= 1 && number <= notes.Count)
		{
			notes.RemoveAt(number - 1);
			Console.WriteLine("Заметка удалена.");
		}
		else
		{
			Console.WriteLine("Неверный номер.");
		}
	}
}