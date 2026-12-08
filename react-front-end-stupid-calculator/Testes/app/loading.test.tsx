import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import Carregando from "@/app/loading";
import { CARREGANDO } from "@/constants/telas";

describe("Carregando", () => {
  it("anuncia que está carregando", () => {
    render(<Carregando />);

    expect(screen.getByRole("status").textContent).toBe(CARREGANDO);
  });
});
