export class GraphLayoutHelper {
    static getNextPosition(totalNodes: number){
        const columns = 4;
        const spacingX = 180;
        const spacingY = 150;
        return {
            x: 100 + (totalNodes % columns) * spacingX,
            y: 100 + Math.floor(totalNodes / columns) * spacingY,
        };
    }
}