/** GET .../index response. */
export interface CorpusIndex {
  /** Raw table of contents. */
  toc: unknown
  /** Section hierarchy. */
  sections: IndexSections | null
  /** Node type statistics. */
  nodeTypes: NodeTypeCount[]
}
