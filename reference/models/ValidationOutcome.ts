/** Verdict of the post-conversion validation (corpora-py POST /validate). */
export interface ValidationOutcome {
  /** Validation verdict. */
  status: ValidationStatus
  /** Failure reasons. */
  reasons: string[] | null
  /** Raw CorpusStats (max_slot, node_types, node_features, edge_features). */
  stats: Record<string, number> | null
}
