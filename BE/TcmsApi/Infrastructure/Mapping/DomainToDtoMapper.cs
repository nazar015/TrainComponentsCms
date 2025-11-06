using Application.Dtos;
using Domain.Entities;

namespace Infrastructure.Mapping
{
    public static class DomainToDtoMapper
    {
        #region Component

        public static ComponentReadDto ToReadDto(this Component component)
        {
            return new ComponentReadDto()
            {
                Id = component.Id,
                UniqueNumber = component.Rule?.UniqueNumber,
                ComponentType = component.Rule?.Name,
                Title = component.Title,
                Comment = component.Comment,
                CreatedOn = component.CreatedOn,
                UpdatedOn = component.UpdatedOn,
                Quantity = component.Quantity,
            };
        }

        public static IEnumerable<ComponentReadDto> ToReadDto(this IEnumerable<Component> components)
        {
            var dtos = components.Select(component => new ComponentReadDto()
            {
                Id = component.Id,
                UniqueNumber = component.Rule?.UniqueNumber,
                ComponentType = component.Rule?.Name,
                Title = component.Title,
                Comment = component.Comment,
                CreatedOn = component.CreatedOn,
                UpdatedOn = component.UpdatedOn,
                Quantity = component.Quantity,
            });

            return dtos;
        }

        public static Component ToDomain(this ComponentCreateDto dto)
        {
            var dataObject = new Component()
            {
                Title = dto.Title,
                Comment = dto.Comment,
                Quantity = dto.Quantity,
                CreatedOn = DateTime.Now,
                UniqueNumber = dto.UniqueNumber
            };

            return dataObject;
        }

        public static Component ToDomain(this ComponentUpdateDto dto)
        {
            var dataObject = new Component()
            {
                Title = dto.Title,
                Comment = dto.Comment,
                Quantity = dto.Quantity,
                UpdatedOn = DateTime.Now
            };

            return dataObject;
        }

        #endregion

        #region Rule

        public static RuleReadDto ToReadDto(this Rule rule)
        {
            return new RuleReadDto()
            {
                Id = rule.Id,
                UniqueNumber = rule.UniqueNumber,
                Name = rule.Name,
                IsQuantityAssignable = rule.IsQuantityAssignable,
                CreatedOn = rule.CreatedOn,
                UpdatedOn = rule.UpdatedOn,
            };
        }

        public static IEnumerable<RuleReadDto> ToReadDto(this IEnumerable<Rule> rules)
        {
            var dtos = rules.Select(rule => new RuleReadDto()
            {
                Id = rule.Id,
                UniqueNumber = rule.UniqueNumber,
                Name = rule.Name,
                IsQuantityAssignable = rule.IsQuantityAssignable,
                CreatedOn = rule.CreatedOn,
                UpdatedOn = rule.UpdatedOn,
            });

            return dtos;
        }

        public static Rule ToDomain(this RuleCreateDto rule)
        {
            var dataObject = new Rule()
            {
                UniqueNumber = rule.UniqueNumber,
                Name = rule.Name,
                IsQuantityAssignable = rule.IsQuantityAssignable,
                CreatedOn = DateTime.Now
            };

            return dataObject;
        }

        public static Rule ToDomain(this RuleUpdateDto rule)
        {
            var dataObject = new Rule()
            {
                UniqueNumber = rule.UniqueNumber,
                Name = rule.Name,
                UpdatedOn = DateTime.Now
            };

            return dataObject;
        }

        #endregion
    }
}
