using DAL.Repository;
using DAL.UnitOfWork;
using Model.Model.User;
using Shared.DTOs;
using Shared.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace ViewModel.ViewModels
{
    public class AuthViewModel : BaseViewModel
    {
        public override string ViewKey => nameof(AuthViewModel);
        private readonly IRepository<User> _userRepo;
        private readonly ILevelRepository _levelRepo;
        private readonly IUnitOfWork _uow;
        public event Action? Authenticated;
        public BindingList<UserDto> Users { get; } = new();
        private UserDto? _selectedUser;
        public UserDto? SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (SetProperty(ref _selectedUser, value))
                    SelectExistingUserCommand.RaiseCanExecuteChanged();
            }
        }
        private string _newUsername = string.Empty;
        public string NewUsername
        {
            get => _newUsername;
            set
            {
                if (SetProperty(ref _newUsername, value))
                    CreateNewUserCommand.RaiseCanExecuteChanged();
            }
        }
        public RelayCommand SelectExistingUserCommand { get; }
        public RelayCommand CreateNewUserCommand { get; }
        public AuthViewModel(IRepository<User> userRepo, ILevelRepository levelRepo, IUnitOfWork uow)
        {
            _userRepo = userRepo ?? throw new ArgumentNullException(nameof(userRepo));
            _levelRepo = levelRepo ?? throw new ArgumentNullException(nameof(levelRepo));
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            SelectExistingUserCommand = new RelayCommand(
                SelectExistingUser,
                () => SelectedUser != null
            );
            CreateNewUserCommand = new RelayCommand(
                CreateNewUser,
                () => !string.IsNullOrWhiteSpace(NewUsername)
            );
            LoadUsers();
        }
        private void LoadUsers()
        {
            Users.Clear();
            foreach (var u in _userRepo.ReadAll())
            {
                Users.Add(new UserDto { Id = u.Id, Username = u.Username });
            }
            SelectedUser = Users.FirstOrDefault();
        }
        private void SelectExistingUser()
        {
            if (SelectedUser == null) return;
            _levelRepo.SetCurrentUserId(SelectedUser.Id);
            Authenticated?.Invoke();
        }
        private void CreateNewUser()
        {
            string trimmedName = NewUsername.Trim();
            if (string.IsNullOrEmpty(trimmedName)) return;
            var newUser = new User { Username = trimmedName };
            _userRepo.Create(newUser);
            _uow.Commit();
            _levelRepo.SetCurrentUserId(newUser.Id);
            Authenticated?.Invoke();
        }
    }
}
