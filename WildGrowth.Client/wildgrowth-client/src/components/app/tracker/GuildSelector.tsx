import SelectInputField from "../../shared/SelectInputField.tsx";
import { useState } from "react";

const GuildSelector = () => {
  const [age, setAge] = useState<string>('');

  return (
      <SelectInputField
        value={age}
        options={[
          { value: '10', label: 'Ten' },
          { value: '20', label: 'Twenty' },
          { value: '30', label: 'Thirty' }
        ]}
        setValueAction={setAge}
        placeholder={'Select Age'}
        variant={'body1'}/>
  );
}

export default GuildSelector;
