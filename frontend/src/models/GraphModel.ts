import type { Edge } from "./Edge";
import type { Node } from "./Node";

export interface GraphModel {
    nodes: Node[];
    edges: Edge[];
}