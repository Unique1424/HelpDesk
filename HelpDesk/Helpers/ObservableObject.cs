namespace HelpDesk.Helpers
{
    /// <summary>
    /// Базовый класс для моделей: уведомляет интерфейс об изменении свойства.
    /// </summary>
    public abstract class ObservableObject : System.ComponentModel.INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}