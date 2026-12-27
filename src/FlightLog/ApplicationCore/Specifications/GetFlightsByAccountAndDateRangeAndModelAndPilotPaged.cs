using DukeSoftware.FlightLog.ApplicationCore.Entities;
using DukeSoftware.FlightLog.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DukeSoftware.FlightLog.ApplicationCore.Specifications
{
    public class GetFlightsByAccountAndDateRangeAndModelAndPilotPaged : GetFlightsByAccountAndDateRangeAndModelAndPilot
    {
        public GetFlightsByAccountAndDateRangeAndModelAndPilotPaged(int accountId, DateTime startDate, DateTime endDate, int modelId, int pilotId, int skip, int take)
            : base(accountId, startDate, endDate, modelId, pilotId)
        {
            ApplyPaging(skip, take);
        }
    }
}
