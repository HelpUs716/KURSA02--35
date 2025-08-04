using KURSA02.Models;
using KURSA02.Services;
using KURSA02.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using KURSA02.ViewModels;
using System.Windows.Data;
using System.Windows;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

namespace KURSA02.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private Repository _repository = new();
        private RepositoryConf _repositoryconf = new();
        private ICollectionView _participantsView;
        private ICollectionView _confPartView;

        public ICollectionView ConfPartView
        {
            get => _confPartView;
            set
            {
                _confPartView = value;
                OnPropertyChanged();
            }
        }

        public ICollectionView ParticipantsView
        {
            get => _participantsView;
            set
            {
                _participantsView = value;
                OnPropertyChanged();
            }
        }

        private Person _selectedSortField;
        public Person SelectedSortField
        {
            get => _selectedSortField;
            set
            {
                _selectedSortField = value;
                OnPropertyChanged(nameof(SelectedSortField));
            }
        }

        private ObservableCollection<Person> _participants=new();
        public ObservableCollection<Person> Participants
        {
            get => _participants;
            set
            {
                _participants = value;
                OnPropertyChanged(nameof(Participants));
            }
        }

        private ObservableCollection<ConferenceParticipation> _confPart = new();
        public ObservableCollection<ConferenceParticipation> ConfPart
        {
            get => _confPart;
            set
            {
                _confPart = value;
                OnPropertyChanged(nameof(ConfPart));
            }
        }

        private ICommand _deleteCommand;
        public ICommand DeleteCommand
        {
            get
            {
                return _deleteCommand ??= new RelayCommand(async (selectedItem) =>
                {
                    if (selectedItem is not Person selectedPerson) return;

                    Person person = selectedPerson as Person;
                    await _repository.DeletePersonAsync(person);
                    Participants.Remove(person);
                });
            }
        }

        private ICommand _editCommand;
        public ICommand EditCommand
        {
            get
            {
                return _editCommand ??= new RelayCommand(async (selectedItem) =>
                {
                    if (selectedItem is not Person selectedPerson) return;

                    Person person = selectedPerson as Person;

                    var window = new AddPersonWindow(person);
                    if (window.ShowDialog() == true)
                    {
                            person.FirstName = window.Person.FirstName;
                            person.LastName = window.Person.LastName;
                            person.MiddleName = window.Person.MiddleName;
                            person.City = window.Person.City;
                            person.Email = window.Person.Email;
                            await _repository.EditPersonAsync(person);
                    }
                });
            }
        }

        private ICommand addPersonCommand;
        public ICommand AddPersonCommand
        {
            get
            {
                return addPersonCommand ??
                  (addPersonCommand = new RelayCommand(async obj =>
                  {
                     await OpenAddPersonWindow();
                  }));
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        private ICommand _editConfCommand;
        public ICommand EditConfCommand
        {
            get
            {
                return _editConfCommand ??= new RelayCommand(async (selectedItem) =>
                {
                    if (selectedItem is not ConferenceParticipation selectedConferenceParticipation) return;

                    ConferenceParticipation conf = selectedConferenceParticipation as ConferenceParticipation;

                    var window = new AddConferenceParticipationWindow(conf);
                    if (window.ShowDialog() == true)
                    {
                        conf.Type = window.ConferenceParticipation.Type;
                        await _repositoryconf.EditConfCommandAsync(conf);
                    }
                });
            }
        }

        private ICommand addConfCommand;
        public ICommand AddConfCommand
        {
            get
            {
                return addConfCommand ??
                  (addConfCommand = new RelayCommand(async obj =>
                  {
                      await OpenAddConferenceParticipationWindow();
                  }));
            }
        }

        private async Task OpenAddConferenceParticipationWindow()
        {
            var window = new AddConferenceParticipationWindow(new ConferenceParticipation());

            if (window.ShowDialog() == true)
            {
                if (window.ConferenceParticipation == null)
                {
                    MessageBox.Show("Ошибка: данные не были сохранены.");
                    return;
                }
                try
                {
                    await _repositoryconf.AddConfCommandAsync(window.ConferenceParticipation);
                    ConfPart.Add(window.ConferenceParticipation);
                    ConfPartView.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            }
        }

        private ICommand _deleteConfCommand;
        public ICommand DeleteConfCommand
        {
            get
            {
                return _deleteConfCommand ??= new RelayCommand(async (selectedItem) =>
                {
                    if (selectedItem is not ConferenceParticipation selectedConferenceParticipation) return;

                    ConferenceParticipation conf = selectedConferenceParticipation as ConferenceParticipation;
                    await _repositoryconf.DeleteConfCommandAsync(conf);
                    ConfPart.Remove(conf);
                });
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public MainViewModel()
        {
            LoadParticipantsAsync();
            LoadConferenceAsync();
        }

        private async void LoadParticipantsAsync()
        {
            using (var db = new DatabaseContext())
            {
                db.Database.EnsureCreated();
                await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = ON;");
            }

            Participants = new ObservableCollection<Person>(await _repository.GetAllPeopleAsync());
        }
        private async void LoadConferenceAsync()
        {
            List<ConferenceParticipation> list =await _repositoryconf.GetAllConfAsync();
            ConfPart = new ObservableCollection<ConferenceParticipation>(await _repositoryconf.GetAllConfAsync());
        }
        private async Task OpenAddPersonWindow()
        {
            var window = new AddPersonWindow(new Person());
            if (window.ShowDialog() == true)
            {
               await _repository.AddParticipantAsync(window.Person);
                Participants.Add(window.Person);
            }
        }

       public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

       
    }
}