using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HelpDesk.Models
{
    /// <summary>
    /// Заявка в службу поддержки.
    /// Свойства уведомляют интерфейс об изменениях, чтобы DataGrid обновлялся
    /// и после редактирования, а не только после перезагрузки списка.
    /// </summary>
    public class Ticket : INotifyPropertyChanged
    {
        private int id;
        private string category = "";
        private string description = "";
        private string priority = "";
        private string status = "";
        private string author = "";
        private DateTime createdDate;

        public int Id
        {
            get { return id; }
            set { SetField(ref id, value); }
        }

        public string Category
        {
            get { return category; }
            set { SetField(ref category, value); }
        }

        public string Description
        {
            get { return description; }
            set { SetField(ref description, value); }
        }

        public string Priority
        {
            get { return priority; }
            set { SetField(ref priority, value); }
        }

        public string Status
        {
            get { return status; }
            set { SetField(ref status, value); }
        }

        public string Author
        {
            get { return author; }
            set { SetField(ref author, value); }
        }

        public DateTime CreatedDate
        {
            get { return createdDate; }
            set { SetField(ref createdDate, value); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Создаёт копию заявки: окно редактирования меняет копию,
        /// а исходная заявка перезаписывается только после нажатия «Сохранить изменения».
        /// </summary>
        public Ticket Clone()
        {
            return (Ticket)MemberwiseClone();
        }
    }
}