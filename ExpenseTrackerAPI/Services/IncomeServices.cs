using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.IServices;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Repositories;
using System.Security.Principal;

namespace ExpenseTrackerAPI.Services
{
    public class IncomeServices : IIncomeServices
    {
        private readonly IIncomeRepository _incomeRepository;
        private readonly IUserRepository _userRepository;

        public IncomeServices(IIncomeRepository incomeRepository, IUserRepository userRepository)
        {
            _incomeRepository = incomeRepository;
            _userRepository = userRepository;
        }

        public IEnumerable<IncomeDTO> GetAll()
        {
            var incomes = _incomeRepository.GetAll();

            return incomes.Select(income => new IncomeDTO
            {
                Id = income.Id,
                Source = income.Source,
                Amount = income.Amount,
                Created = income.Created,
                Updated = income.Updated,
            });
        }

        public IncomeDTO GetById(Guid id)
        {
            var income =  _incomeRepository.GetById(id);

            if (income == null) throw new Exception("Income not found.");

            return new IncomeDTO
            {
                Id =  income.Id,
                Source = income.Source,
                Amount = income.Amount,
                Created = income.Created,
                Updated = income.Updated
            };
        }

        public IncomeDTO Create(IncomeCreateDTO incomeDTO)
        {
            var user = _userRepository.GetById(incomeDTO.UserId);

            if (user == null)
            {
                throw new ArgumentException($"User with ID '{incomeDTO.UserId}' not found.");
            }

            Income income = new Income
            {
                User = user,
                Source = incomeDTO.Source,
                Amount = incomeDTO.Amount 
            };

            var isSuccess = _incomeRepository.Create(income);
            if (!isSuccess) throw new Exception("Failed to create income.");

            var createdIncome = _incomeRepository.GetById(income.Id);
            if (createdIncome == null) throw new Exception("Created income is not found.");

            return new IncomeDTO
            {
                Id = createdIncome.Id,
                Source = createdIncome.Source,
                Amount = createdIncome.Amount,
                Created = createdIncome.Created,
                Updated = createdIncome.Updated
            };
        }

        public IncomeDTO Update(IncomeUpdateDTO incomeDTO)
        {
            var income = _incomeRepository.GetById(incomeDTO.Id);
            if (income == null) throw new Exception("Income not found.");

            if (!string.IsNullOrEmpty(incomeDTO.Source)) income.Source = incomeDTO.Source; 
            if (incomeDTO.Amount.HasValue && incomeDTO.Amount > 0) income.Amount = (decimal)incomeDTO.Amount;

            income.Updated = DateTime.Now;

            var isSuccess =  _incomeRepository.Update(income);
            if (!isSuccess) throw new Exception("Failed to update income.");

            var updatedIncome = _incomeRepository.GetById(income.Id);
            if (updatedIncome == null) throw new Exception("Updated income is not found.");

            return new IncomeDTO
            {
                Id = updatedIncome.Id,
                Source = updatedIncome.Source,
                Amount = updatedIncome.Amount,
                Created = updatedIncome.Created,
                Updated = updatedIncome.Updated,
            };
        }

        public void Delete(Guid id)
        {
            var income = _incomeRepository.GetById(id);

            if (income == null) throw new Exception("Income not found");

            _incomeRepository.Delete(income);
        }

        public IEnumerable<IncomeDTO> GetPaginated(int currentPage, int itemsPerPage)
        {
            var incomes = _incomeRepository.GetPaginated(currentPage, itemsPerPage);

            return incomes.Select(income => new IncomeDTO
            {
                Id = income.Id,
                Source = income.Source,
                Amount = income.Amount,
                Created = income.Created,
                Updated = income.Updated,
            });
        }

        public int GetTotalPages(int itemsPerPage)
        {
            return _incomeRepository.GetTotalPages(itemsPerPage);
        }

    }
}
