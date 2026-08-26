import api from "../api/graphApi";

export class ExecutionService {
    
    static async getExecutionHistory(graphId: string){
        const response = await api.get(`/graphs/${graphId}/executions`);
        
        console.log("🔎 EXECUTION API RAW:", response);
        console.log("🔎 EXECUTION API DATA:", response.data);
        
        return response.data;
    }
}