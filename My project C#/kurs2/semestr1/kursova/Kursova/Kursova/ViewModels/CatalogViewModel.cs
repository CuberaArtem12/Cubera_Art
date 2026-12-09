using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using Kursova.Service;
using Kursova.interfaces;
using Kursova.Command;
using System.Windows.Navigation;
using Kursova.enums;
namespace Kursova.ViewModel
{
    class CatalogViewModel : INotifyPropertyChanged
    {
        private readonly User curUser;
        private readonly IAnomalyDialogService dialogService;
        private readonly IFilter filterserv;
        private readonly ISorted sorterserv;
        private readonly IFileService<Anomaly> fileService;
        private readonly IMessageService messageService;
        private readonly ILogService logService;
        private Anomaly? _slectedsAnomaly;
        private string? _filterClass = "Усі класи";
        private string? _filterStatus = "Усі статуси";
        private string? _filterYear = "Усі роки";
        private string _searchText="";
        private string sortMode= "▲";
        private List<Anomaly> Anomalies=new List<Anomaly>();
        public ObservableCollection<Anomaly> ShowAnomalies { get; } = new ObservableCollection<Anomaly>();
        public ObservableCollection<string> YearsAnomaly { get; } = new ObservableCollection<string>();

        public string? FilterClass
        {
            get => _filterClass;
            set
            {
                if (_filterClass == value) return;
                _filterClass = value;
                OnPropertyChanged(nameof(FilterClass));
                ShowAnomaliesInPage();
            }
        }
        public string? FilterStatus
        {
            get => _filterStatus;
            set
            {
                if (_filterStatus == value) return;
                _filterStatus = value;
                OnPropertyChanged(nameof(FilterStatus));
                ShowAnomaliesInPage();
            }
        }
        public string? FilterYear
        {
            get => _filterYear;
            set
            {
                if (_filterYear == value) return;
                _filterYear = value;
                OnPropertyChanged(nameof(FilterYear));
                ShowAnomaliesInPage();
            }
        }
        public string SearchText{
            get => _searchText;
            set
            {
                if (_searchText == value) return;
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                 ShowAnomaliesInPage();
            }
        }
        public string SortMode
        {
            get => sortMode;
            set
            {
                if (sortMode == value) return;
                sortMode = value;
                OnPropertyChanged(nameof(SortMode));
                ShowAnomaliesInPage();
            }
        }
        public Anomaly? SelectedAnomaly {
            get => _slectedsAnomaly;
            set 
            {
                if (_slectedsAnomaly == value) return;
                _slectedsAnomaly = value;
                OnPropertyChanged(nameof(SelectedAnomaly));
            }
        }
        public CatalogViewModel(User user,IAnomalyDialogService _dialogServ,IFilter _filter,ISorted _sorted,IFileService<Anomaly> fileService,IMessageService _messageService,ILogService _logService) {
            curUser=user;
            dialogService = _dialogServ;
            filterserv=_filter;
            sorterserv = _sorted;
            messageService = _messageService;
            logService= _logService;
            this.fileService = fileService;
            Load();
            AddCommand = new AsyncRelayCommand(AddAnomaly);
            RemoveCommand=new AsyncRelayCommand(RemoveAnomaly, CanEditandDelete);
            EditCommand=new AsyncRelayCommand(EditAnomaly, CanEditandDelete);

        }
        private bool isModeSort => sortMode == "▼";
        private string GetUserTag() => $"#{curUser.BadgeId} | {curUser.Login}";
        private List<Anomaly> GetAccessibleAnomalies()
        {
            return Anomalies.Where(a => curUser.CanView(a)).ToList();
        }
        public bool AcessToolButon => curUser.ClearanceLevel > 2;
        private bool CanEditandDelete(object? par) {
            return SelectedAnomaly != null;
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand RemoveCommand { get; }
        public async Task AddAnomaly(object? prameter) {
            var anomaly = new Anomaly();
            bool IsShow = dialogService.OpenWindowRegistForm(anomaly, Anomalies, null);
            if (IsShow == true)
            {

                Anomalies.Insert(0, anomaly);
                UpdateYears();
                ShowAnomaliesInPage();
                SelectedAnomaly = anomaly;
                await SaveDataAsync();
                logService.Log(GetUserTag(), $"Додав нову аномалію: {anomaly.Code}");
            }
        }
        public async Task EditAnomaly(object? prameter)
        {
            if (SelectedAnomaly == null) return;
            var anomalyedit = SelectedAnomaly;
            var CloneAnomaly = SelectedAnomaly.Clone();
            bool IsShow = dialogService.OpenWindowRegistForm(CloneAnomaly, Anomalies, anomalyedit);
            if (IsShow == true)
            {

                SelectedAnomaly.CopyFrom(CloneAnomaly);
                UpdateYears();
                ShowAnomaliesInPage();
                await SaveDataAsync();
                logService.Log(GetUserTag(), $"Відредагував аномалію: {CloneAnomaly.Code}");

            }

        }
        public async Task RemoveAnomaly(object? prameter)
        {
            if (SelectedAnomaly == null) return;
            string removeAnomalyCode = SelectedAnomaly.Code;
            string queryremove = $"чи справді хочете видалити {SelectedAnomaly.Code}?";
            var IsRemove = messageService.Message(queryremove,"Пітвердження", MessageMode.СonfirmMode);
            if (IsRemove == true)
            {
                Anomalies.Remove(SelectedAnomaly);
                SelectedAnomaly = null;
                UpdateYears();
                ShowAnomaliesInPage();
                await SaveDataAsync();
                logService.Log(GetUserTag(), $"Видалив аномалію: {removeAnomalyCode}");
            }
        }
        private async Task  SaveDataAsync()
        {
            try
            {
                 await fileService.SaveAsync(Anomalies);
            }
            catch (Exception ex)
            {
                logService.Log(GetUserTag(), $"Помилка збереження даних: {ex.Message}");
                messageService.Message($"Не вдалося зберегти дані: {ex.Message}", "Помилка", MessageMode.OKMode);
            }
        }
        private async void Load() {
            try
            {
                Anomalies = await fileService.LoadAsync();
                UpdateYears();
                ShowAnomaliesInPage();
            }
            catch (Exception ex)
            {
                string error = $"Помилка під час вивантаження даних {ex.Message}";
                logService.Log(GetUserTag(), error);
                messageService.Message(error,"Помилка", MessageMode.OKMode);
            }
        }
        public void UpdateYears() {
            var current = _filterYear;

            YearsAnomaly.Clear();
            YearsAnomaly.Add("Усі роки");

            var years = Anomalies
                .Where(x => curUser.CanView(x))
                .Select(x => x.DiscoveredDate.Year)
                .Distinct()
                .OrderByDescending(x => x);

            foreach (var year in years)
            {
                YearsAnomaly.Add(year.ToString());
            }

            _filterYear = current != null && YearsAnomaly.Contains(current)
                ? current
                : "Усі роки";

            OnPropertyChanged(nameof(FilterYear));
        }

        
      
        public void ShowAnomaliesInPage()
        {
            var selected = SelectedAnomaly;
            ShowAnomalies.Clear();
            var filtered = filterserv.Filter(GetAccessibleAnomalies(),
             _filterClass,
             _filterStatus,
             _filterYear,
             _searchText);
            var sorted = sorterserv.SortedCode(filtered, isModeSort);
            foreach (var anomaly in sorted)
            {
                ShowAnomalies.Add(anomaly);
            }
            if (selected != null && ShowAnomalies.Contains(selected))
                SelectedAnomaly = selected;
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
