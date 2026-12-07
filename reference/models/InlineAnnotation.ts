/** An inline markup annotation anchored to a corpus location, with provenance. */
export interface InlineAnnotation {
  /** Anchored corpus location; requires a block node and range. */
  target: Reference
  /** The inline markup payload. */
  value: InlineMarkup
  /** Origin of this annotation. */
  provenance: Provenance
}
