import { useRef } from "react";
import { ExecutionService } from "../services/ExecutionService";


export function useExecutionPolling(){
    const timer = useRef<number>(0);
    
    function stop() {
        if (timer.current) {
            clearInterval(timer.current);
            //timer.current = undefined;
        }
    }
    
    async function start(
        graphId: string,
        onCompleted: (execution: any) => void
    ) {
        stop();

        timer.current = window.setInterval(async () =>{
            const response =
                await ExecutionService.getExecutionHistory(graphId);
            console.log("🔎 POLLING RESPONSE:", response);
            console.log("🔎 POLLING EXECUTIONS:", response.data);
            const executions = response.data;
            console.log("🔎 POLLING AFTER EXECUTIONS :", 
                JSON.stringify(executions, null, 2));
            if (executions.length === 0) 
                return;

            stop();

            onCompleted(executions[0]);
        }, 2000);
    }

    return { start, stop };
}
