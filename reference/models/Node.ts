/** A document content node: a structural section or a leaf block. */
export type Node = ({ type: "section" } & Section) | ({ type: "block" } & Block)
