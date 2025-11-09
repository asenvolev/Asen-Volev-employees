export interface EmployeesPair {
    employeeId1: number;
    employeeId2: number;
    projectId : number;
    daysWorked : number;
}


export interface EmployeesPairSummary {
    employeeId1: number;
    employeeId2: number;
    totalDays : number;
    details : EmployeesPair[];
}