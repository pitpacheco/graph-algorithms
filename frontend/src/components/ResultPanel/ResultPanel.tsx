interface Props {
    message: string;
    shortestPath: string[];
    totalCost: number;
}

export default function ResultPanel({ 
    message,
    shortestPath,
    totalCost
}: Props){
    return (
        <div>
            <h2>Resultado</h2>
            <p>{message}</p>
            <p>{shortestPath.join(" -> ")}</p>
            <p>Costo: {totalCost}</p>
        </div>
    );
}