using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;

namespace ToDoMaui_Listview;

public partial class MainPage : ContentPage
{
    ObservableCollection<ToDoClass> todoList = new ObservableCollection<ToDoClass>();
    ToDoClass selectedToDo = null;
    int nextId = 1;

    public MainPage()
    {
        InitializeComponent();
        todoLV.ItemsSource = todoList;
    }

    private void AddToDoItem(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            var todo = new ToDoClass
            {
                id = nextId++,
                title = titleEntry.Text,
                detail = detailsEditor.Text
            };
            todoList.Add(todo);
            titleEntry.Text = "";
            detailsEditor.Text = "";
        }
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is ToDoClass todo)
        {
            selectedToDo = todo;
            titleEntry.Text = todo.title;
            detailsEditor.Text = todo.detail;
            addBtn.IsVisible = false;
            editBtn.IsVisible = true;
            cancelBtn.IsVisible = true;
        }
    }

    private void EditToDoItem(object sender, EventArgs e)
    {
        if (selectedToDo != null)
        {
            selectedToDo.title = titleEntry.Text;
            selectedToDo.detail = detailsEditor.Text;
            todoLV.SelectedItem = null;
            selectedToDo = null;
            titleEntry.Text = "";
            detailsEditor.Text = "";
            addBtn.IsVisible = true;
            editBtn.IsVisible = false;
            cancelBtn.IsVisible = false;
        }
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        todoLV.SelectedItem = null;
        selectedToDo = null;
        titleEntry.Text = "";
        detailsEditor.Text = "";
        addBtn.IsVisible = true;
        editBtn.IsVisible = false;
        cancelBtn.IsVisible = false;
    }

    private void DeleteToDoItem(object sender, EventArgs e)
    {
        if (sender is Button btn && int.TryParse(btn.ClassId, out int id))
        {
            var todo = todoList.FirstOrDefault(t => t.id == id);
            if (todo != null)
            {
                todoList.Remove(todo);
                if (selectedToDo == todo)
                {
                    CancelEdit(sender, e);
                }
            }
        }
    }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        // Optional: Deselect item after tap
        todoLV.SelectedItem = null;
    }
}
