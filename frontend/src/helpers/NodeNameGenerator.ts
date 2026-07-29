export class NodeNameGenerator{
  static getNextNodeId(existingIds: string[]): string {
    let code = 65;
    while(existingIds.includes(String.fromCharCode(code))){
      code++;
    }
    return String.fromCharCode(code);
  }
}

