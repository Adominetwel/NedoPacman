using DAL.Repository;
using DAL.UnitOfWork;
using NedoPacmanVuZ.Model.GameLevel;
using Shared.DTOs;
using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace ViewModel.ViewModels
{
    public class LevelSelectViewModel : BaseViewModel
    {
        public override string ViewKey => nameof(LevelSelectViewModel);
        private readonly ILevelRepository _levelRepo;
        private readonly IUnitOfWork _uow;
        public event Action<LevelDto>? LevelSelected;
        public ObservableCollection<LevelDto> Levels { get; } = new();
        private LevelDto? _selectedLevel;
        public LevelDto? SelectedLevel
        {
            get => _selectedLevel;
            set
            {
                if (SetProperty(ref _selectedLevel, value))
                    StartLevelCommand.RaiseCanExecuteChanged();
            }
        }
        public RelayCommand StartLevelCommand { get; }
        public RelayCommand ResetProgressCommand { get; }
        public LevelSelectViewModel(ILevelRepository levelRepo, IUnitOfWork uow)
        {
            _levelRepo = levelRepo ?? throw new ArgumentNullException(nameof(levelRepo));
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            StartLevelCommand = new RelayCommand(
                StartSelectedLevel,
                () => SelectedLevel != null
            );
            ResetProgressCommand = new RelayCommand(ResetProgress);
            LoadLevels();
        }
        private void LoadLevels()
        {
            Levels.Clear();
            foreach (var lvl in _levelRepo.ReadAll())
            {
                Levels.Add(new LevelDto
                {
                    Id = lvl.Id,
                    Name = lvl.Name,
                    ModeName = lvl.GameMode.ModeId.Replace("mode.", ""),
                    IsPassed = lvl.IsPassed
                });
            }

            SelectedLevel = Levels.FirstOrDefault();
        }
        private void StartSelectedLevel()
        {
            if (SelectedLevel == null) return;
            LevelSelected?.Invoke(SelectedLevel);
        }
        private void ResetProgress()
        {
            _levelRepo.ResetAllProgress();
            _uow.Commit();
            int currentSelectedId = SelectedLevel?.Id ?? 0;
            LoadLevels();
            if (currentSelectedId != 0)
            {
                SelectedLevel = Levels.FirstOrDefault(l => l.Id == currentSelectedId);
            }
        }
    }
}
