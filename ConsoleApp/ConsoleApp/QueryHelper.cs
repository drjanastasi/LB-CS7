using ConsoleApp.Model;
using ConsoleApp.Model.Enum;
using ConsoleApp.OutputTypes;
using System;
using System.Collections.Generic;
using System.Linq;
namespace ConsoleApp;

public class QueryHelper : IQueryHelper
{
    /// <summary>
    /// Get Deliveries that has payed
    /// </summary>
    public IEnumerable<Delivery> Paid(IEnumerable<Delivery> deliveries) 
    //TODO: Завдання 1
    {
        return deliveries
            .Where(d => !string.IsNullOrEmpty(d.PaymentId));
    }
     
    // 
    /// <summary>
    /// Get Deliveries that now processing by system (not Canceled or Done)
    /// </summary>
    public IEnumerable<Delivery> NotFinished(IEnumerable<Delivery> deliveries){//TODO: Завдання 2
        return deliveries
            .Where(d => d.Status != DeliveryStatus.Done && d.Status != DeliveryStatus.Cancelled);
    }
    
    /// <summary>
    /// Get DeliveriesShortInfo from deliveries of specified client
    /// </summary>
    public IEnumerable<DeliveryShortInfo> DeliveryInfosByClient(IEnumerable<Delivery> deliveries, string clientId) => //TODO: Завдання 3
        deliveries
            .Where(d => d.ClientId == clientId)
            .Select(d => new DeliveryShortInfo
            {
                Id = d.Id,
                StartCity = d.Direction.Origin.City,
                EndCity = d.Direction.Destination.City,
                ClientId = d.ClientId,
                Type = d.Type,
                LoadingPeriod = d.LoadingPeriod,
                ArrivalPeriod = d.ArrivalPeriod,
                Status = d.Status,
                CargoType = d.CargoType
            })
            .OrderBy(d => d.Id);
    
    
    /// <summary>
    /// Get first ten Deliveries that starts at specified city and have specified type
    /// </summary>
    public IEnumerable<Delivery> DeliveriesByCityAndType(IEnumerable<Delivery> deliveries, string cityName, DeliveryType type)//TODO: Завдання 4
    {
        return deliveries
            .Where (d => d.Direction.Origin.City == cityName && d.Type == type)
            .Take(10);
    }
    
    /// <summary>
    /// Order deliveries by status, then by start of loading period
    /// </summary>
    public IEnumerable<Delivery> OrderByStatusThenByStartLoading(IEnumerable<Delivery> deliveries)//TODO: Завдання 5
    {
         return deliveries
             .OrderBy(d => d.Status)
             .ThenBy( d => d.LoadingPeriod.Start);
    }

    /// <summary>
    /// Count unique cargo types
    /// </summary>
    public int CountUniqCargoTypes(IEnumerable<Delivery> deliveries){ //TODO: Завдання 6
        return deliveries
            .Select(d => d.CargoType)
            .Distinct()
            .Count();
    }
    /// <summary>
    /// Group deliveries by status and count deliveries in each group
    /// </summary>
    public Dictionary<DeliveryStatus, int> CountsByDeliveryStatus(IEnumerable<Delivery> deliveries) {//TODO: Завдання 7
        return deliveries
            .GroupBy(d => d.Status)
            .ToDictionary(g => g.Key, g => g.Count());
    }
    /// <summary>
    /// Group deliveries by start-end city pairs and calculate average gap between end of loading period and start of arrival period (calculate in minutes)
    /// </summary>
    public IEnumerable<AverageGapsInfo> AverageTravelTimePerDirection(IEnumerable<Delivery> deliveries) //TODO: Завдання 8
        {
            return deliveries
            .GroupBy(d => new
            {
                Start = d.Direction.Origin.City,
                End = d.Direction.Destination.City
            })
            .Select(g => new AverageGapsInfo
            {
                StartCity = g.Key.Start,
                EndCity = g.Key.End,
                AverageGap = g.Average( d=>(d.ArrivalPeriod.Start.Value - d.LoadingPeriod.End.Value).TotalMinutes)
            })
            .OrderBy(a => a.StartCity)
            .ThenBy(a => a.EndCity);
        }
    /// <summary>
    /// Paging helper
    /// </summary>
    public IEnumerable<TElement> Paging<TElement, TOrderingKey>(IEnumerable<TElement> elements,
        Func<TElement, TOrderingKey> ordering,
        Func<TElement, bool>? filter = null,
        int countOnPage = 100,
        int pageNumber = 1)  //TODO: Завдання 9 
        {
            return elements
                .Where(e=> filter == null || filter(e))
                .OrderBy(ordering)
                .Skip((pageNumber - 1) * countOnPage)
                .Take(countOnPage);
        }
}