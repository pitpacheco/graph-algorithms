import api from "../api/graphApi";
import type { GraphExecutionRequest } from "../models/GraphExecutionRequest";

export class GraphService {
    constructor() {
    }
    static async healthCheck() {
        const response = await api.get("/HealthFunction");
        return response.data;
    }

    static async executeAlgorithm(request: GraphExecutionRequest) {
        const response = await api.post("/ExecuteGraphAlgorithm", request);
        return response.data;
    }
}
