import { fireEvent, render, screen } from "@testing-library/react-native";
import { OtpInput } from "../components/OtpInput";

it("reports Arabic-Indic digits as ASCII", async () => {
  const onChange = jest.fn();
  await render(
    <OtpInput value="" onChange={onChange} length={6} editable hasError={false} accessibilityLabel="Code" />,
  );

  await fireEvent.changeText(screen.getByLabelText("Code"), "١٢٣۴۵۶");

  expect(onChange).toHaveBeenCalledWith("123456");
});
